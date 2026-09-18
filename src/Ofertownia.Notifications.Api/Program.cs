using System.Text.Json;
using System.Text.Json.Serialization;
using Npgsql;
using Ofertownia.Notifications.Api.Endpoints;
using Ofertownia.Notifications.Api.Handlers;
using Ofertownia.Notifications.Api.Http;
using Ofertownia.Notifications.Clients;
using Ofertownia.Notifications.Database;
using Ofertownia.Notifications.Email;
using Ofertownia.Notifications.Templates;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = PolishProblemTitles.Apply);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp =>
    NpgsqlDataSource.Create(sp.GetRequiredService<IConfiguration>().GetDatabaseConnectionString()));
builder.Services.AddDatabaseMigrations();

builder.Services.AddSingleton<TemplatesRepository>();
builder.Services.AddSingleton<TemplateRenderer>();

builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();

builder.Services.AddServiceClient<OffersClient>("Offers");
builder.Services.AddServiceClient<CandidatesClient>("Candidates");

builder.Services.AddScoped<HealthHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.Services.MigrateDatabase();

app.MapHealthEndpoints();

app.Run();

public partial class Program;
