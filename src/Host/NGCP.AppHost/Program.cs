var builder = DistributedApplication.CreateBuilder(args);

// ── PostgreSQL with PGMQ ────────────────────────────────────────────
var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume()
    .AddDatabase("ngcp");

// ── NGCP Host (All Roles for Development) ───────────────────────────
var ngcp = builder.AddProject<Projects.NGCP_Host>("ngcp")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithEnvironment("NGCP_ROLE", "all")
    .WithExternalHttpEndpoints();

builder.Build().Run();
