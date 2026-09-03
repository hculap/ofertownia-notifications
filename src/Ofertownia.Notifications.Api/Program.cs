using Npgsql;
using Ofertownia.Notifications.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp =>
    NpgsqlDataSource.Create(sp.GetRequiredService<IConfiguration>().GetDatabaseConnectionString()));
builder.Services.AddDatabaseMigrations();

var app = builder.Build();

app.Services.MigrateDatabase();

app.Run();

public partial class Program;
