using Darts.Application.Abstractions.Persistence;
using Darts.Application.Matches;
using Darts.Application.Players;
using Darts.Application.Settings;
using Darts.Infrastructure.Persistence.Sqlite;
using Darts.Infrastructure.Persistence.Sqlite.Repositories;
using Darts.Web.Components;
using Darts.Web.Services;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string databaseDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(databaseDirectory);

string configuredConnectionString = builder.Configuration.GetConnectionString("DartsDatabase")
    ?? $"Data Source={Path.Combine(databaseDirectory, "darts-mvp.db")}";

builder.Services.AddSingleton(new SqliteDatabaseOptions(configuredConnectionString));
builder.Services.AddSingleton<SqliteConnectionFactory>();
builder.Services.AddSingleton<SqliteDatabaseInitializer>();

builder.Services.AddScoped<IPlayerProfileRepository, SqlitePlayerProfileRepository>();
builder.Services.AddScoped<IMatchRepository, SqliteMatchRepository>();
builder.Services.AddScoped<IAppSettingsRepository, SqliteAppSettingsRepository>();
builder.Services.AddScoped<ICompletedMatchHistoryRepository, SqliteCompletedMatchHistoryRepository>();

builder.Services.AddScoped<PlayerProfileService>();
builder.Services.AddScoped<MatchSetupService>();
builder.Services.AddScoped<MatchPlayService>();
builder.Services.AddScoped<AppSettingsService>();
builder.Services.AddScoped<PhaseOneMvpService>();

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    SqliteDatabaseInitializer databaseInitializer = scope.ServiceProvider.GetRequiredService<SqliteDatabaseInitializer>();
    await databaseInitializer.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSerilogRequestLogging();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
