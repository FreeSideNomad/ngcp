using System.Collections.Concurrent;
using System.Globalization;
using AccountServicing.Domain.Configuration;
using Flee.PublicTypes;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Evaluates expressions for account calculations using Flee with expression caching.
///
/// Expression syntax:
/// - position names directly: principal, accrued, current
/// - property names directly: advance, payment
/// - valueDatedProperty.GetValue(valueDate) for value-dated properties
/// - rateName.GetRate(valueDate, amount) for rate lookups
/// - transactionAmount for transaction context
/// - startDate for account start date (DateTime, supports .AddMonths(n) etc.)
/// - valueDate for current valuation date (DateTime)
/// - Arithmetic: *, /, +, -
/// </summary>
public sealed class ExpressionEvaluator
{
    // Cache compiled expressions keyed by expression + variable names
    private static readonly ConcurrentDictionary<string, CachedExpression> _cache = new();

    /// <summary>
    /// Evaluates an expression with the given context.
    /// </summary>
    public static object? Evaluate(string expression, EvaluationContext context)
    {
        expression = expression.Trim();

        // Handle direct variable reference from context
        if (context.Variables.TryGetValue(expression, out var directValue))
        {
            return directValue;
        }

        // Handle numeric literals
        if (decimal.TryParse(expression, NumberStyles.Any, CultureInfo.InvariantCulture, out var numericValue))
        {
            return numericValue;
        }

        // Use Flee with cached expressions
        return EvaluateWithCaching(expression, context);
    }

    /// <summary>
    /// Evaluates an expression and returns the result as decimal.
    /// </summary>
    public static decimal EvaluateDecimal(string expression, EvaluationContext context)
    {
        var result = Evaluate(expression, context);
        return Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Evaluates an expression and returns the result as DateOnly.
    /// </summary>
    public static DateOnly EvaluateDate(string expression, EvaluationContext context)
    {
        var result = Evaluate(expression, context);
        return result switch
        {
            DateOnly d => d,
            DateTime dt => DateOnly.FromDateTime(dt),
            _ => throw new InvalidOperationException($"Expected date result, got {result?.GetType().Name}")
        };
    }

    private static object? EvaluateWithCaching(string expression, EvaluationContext context)
    {
        // Build the variable dictionary
        var variables = BuildVariables(context);

        // Create cache key from expression + sorted variable names
        var variableNames = string.Join(",", variables.Keys.OrderBy(k => k));
        var cacheKey = $"{expression}|{variableNames}";

        // Get or create cached expression
        var cached = _cache.GetOrAdd(cacheKey, _ => CreateCachedExpression(expression, variables));

        // Update variable values and evaluate
        lock (cached.SyncLock)
        {
            foreach (var (name, value) in variables)
            {
                cached.Context.Variables[name] = value;
            }

            try
            {
                return cached.Expression.Evaluate();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error evaluating expression: {expression}", ex);
            }
        }
    }

    private static CachedExpression CreateCachedExpression(string expression, Dictionary<string, object> variables)
    {
        var fleeContext = new ExpressionContext();
        fleeContext.Options.ParseCulture = CultureInfo.InvariantCulture;
        fleeContext.Imports.AddType(typeof(Math));
        fleeContext.Imports.AddType(typeof(decimal));
        fleeContext.Imports.AddType(typeof(DateUtility));

        // Add all variables to establish types
        foreach (var (name, value) in variables)
        {
            fleeContext.Variables[name] = value;
        }

        try
        {
            var compiled = fleeContext.CompileDynamic(expression);
            return new CachedExpression(fleeContext, compiled);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Error compiling expression: {expression}", ex);
        }
    }

    private static Dictionary<string, object> BuildVariables(EvaluationContext context)
    {
        var variables = new Dictionary<string, object>();

        // Built-in variables
        variables["valueDate"] = context.ValueDate.ToDateTime(TimeOnly.MinValue);

        if (context.Account != null)
        {
            variables["startDate"] = context.Account.StartDate.ToDateTime(TimeOnly.MinValue);

            // Positions
            foreach (var position in context.Account.Positions)
            {
                variables[position.Key] = position.Value.Amount;
            }

            // Regular properties
            foreach (var prop in context.Account.Properties)
            {
                if (prop.Value != null)
                {
                    variables[prop.Key] = prop.Value is decimal d
                        ? d
                        : Convert.ToDecimal(prop.Value, CultureInfo.InvariantCulture);
                }
            }

            // Dates
            foreach (var date in context.Account.Dates)
            {
                variables[date.Key] = date.Value.ToDateTime(TimeOnly.MinValue);
            }

            // Value-dated property accessors
            foreach (var vdProp in context.Account.ValueDatedProperties)
            {
                variables[vdProp.Key] = new ValueDatedPropertyWrapper(vdProp.Value);
            }
        }

        if (context.Transaction != null)
        {
            variables["transactionAmount"] = context.Transaction.Amount;
        }

        // Rate types
        if (context.AccountType != null)
        {
            foreach (var rateType in context.AccountType.RateTypes)
            {
                variables[rateType.Key] = new RateTypeWrapper(rateType.Value, () => context.ValueDate);
            }
        }

        return variables;
    }

    /// <summary>
    /// Clears the expression cache. Useful for testing.
    /// </summary>
    public static void ClearCache()
    {
        _cache.Clear();
    }
}

/// <summary>
/// Cached compiled expression with its context.
/// </summary>
internal sealed class CachedExpression
{
    public ExpressionContext Context { get; }
    public IDynamicExpression Expression { get; }
    public object SyncLock { get; } = new();

    public CachedExpression(ExpressionContext context, IDynamicExpression expression)
    {
        Context = context;
        Expression = expression;
    }
}

/// <summary>
/// Wrapper for RateType to expose GetRate method to Flee expressions.
/// </summary>
public sealed class RateTypeWrapper
{
    private readonly RateType _rateType;
    private readonly Func<DateOnly> _getValueDate;

    public RateTypeWrapper(RateType rateType, Func<DateOnly> getValueDate)
    {
        _rateType = rateType;
        _getValueDate = getValueDate;
    }

    /// <summary>
    /// Gets rate for the given date and amount.
    /// Called as: interest.GetRate(valueDate, principal)
    /// </summary>
    public decimal GetRate(DateTime valueDate, decimal amount)
    {
        return _rateType.GetRate(DateOnly.FromDateTime(valueDate), amount);
    }

    /// <summary>
    /// Gets rate using implicit value date from context.
    /// Called as: interest.GetRate(principal)
    /// </summary>
    public decimal GetRate(decimal amount)
    {
        return _rateType.GetRate(_getValueDate(), amount);
    }
}

/// <summary>
/// Wrapper for value-dated properties to expose accessor to Flee expressions.
/// Called as: monthlyFee.GetValue(valueDate)
/// </summary>
public sealed class ValueDatedPropertyWrapper
{
    private readonly PropertyValue _propertyValue;

    public ValueDatedPropertyWrapper(PropertyValue propertyValue)
    {
        _propertyValue = propertyValue;
    }

    /// <summary>
    /// Gets value for the given date.
    /// </summary>
    public decimal GetValue(DateTime valueDate)
    {
        var value = _propertyValue[DateOnly.FromDateTime(valueDate)];
        return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// Context for expression evaluation.
/// </summary>
public sealed record EvaluationContext
{
    public Account? Account { get; init; }
    public AccountType? AccountType { get; init; }
    public DateOnly ValueDate { get; init; }
    public Transaction? Transaction { get; init; }
    public Dictionary<string, object?> Variables { get; init; } = new();
}
