using AccountServicing.Registration;
using NGCP.Api.Composition;
using NGCP.Web.Composition;
using NGCP.Worker.Composition;

var builder = WebApplication.CreateBuilder(args);

// Determine role: CLI argument takes precedence over environment variable
var role = GetRole(args)
    ?? Environment.GetEnvironmentVariable("NGCP_ROLE")
    ?? "all";

Console.WriteLine($"Starting NGCP with role: {role}");

// ── Shared Infrastructure (Always) ─────────────────────────────────
// builder.Services.AddSharedInfrastructure(builder.Configuration);

// ── Bounded Context Modules (Always) ───────────────────────────────
builder.Services.AddAccountServicing(builder.Configuration);
// builder.Services.AddCustomer(builder.Configuration);        // future
// builder.Services.AddPayments(builder.Configuration);        // future

// ── Role-Specific Services ─────────────────────────────────────────
if (role is "api" or "all")
{
    builder.Services.AddApiServices();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

if (role is "worker" or "all")
{
    builder.Services.AddAccountServicingWorker();
    // builder.Services.AddCustomerWorker();                   // future
    // builder.Services.AddPaymentsWorker();                   // future
    builder.Services.AddWorkerServices(builder.Configuration);
}

if (role is "ui" or "all")
{
    builder.Services.AddWebServices();
    builder.Services.AddRazorPages();
}

// ── Health Checks ──────────────────────────────────────────────────
builder.Services.AddHealthChecks();

var app = builder.Build();

// ── Middleware ─────────────────────────────────────────────────────
app.UseHealthChecks("/health");

if (role is "api" or "all")
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Map all BC endpoints
    app.MapAccountServicingEndpoints();
    // app.MapCustomerEndpoints();                             // future
    // app.MapPaymentsEndpoints();                             // future
}

if (role is "ui" or "all")
{
    app.UseStaticFiles();
    app.UseRouting();
    app.MapRazorPages();
}

// Default route for development
app.MapGet("/", () => Results.Redirect("/swagger"));

await app.RunAsync();

static string? GetRole(string[] args)
{
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (args[i] == "--role")
            return args[i + 1];
    }
    return null;
}
