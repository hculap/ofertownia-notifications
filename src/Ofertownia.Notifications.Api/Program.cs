using System.Text.Json;
using System.Text.Json.Serialization;
using Dapper;
using MassTransit;
using Npgsql;
using Ofertownia.Notifications;
using Ofertownia.Notifications.Api.Endpoints;
using Ofertownia.Notifications.Api.Handlers;
using Ofertownia.Notifications.Api.Http;
using Ofertownia.Notifications.Api.Messaging;
using Ofertownia.Notifications.Clients;
using Ofertownia.Notifications.Consumers;
using Ofertownia.Notifications.Database;
using Ofertownia.Notifications.Email;
using Ofertownia.Notifications.Log;
using Ofertownia.Notifications.Seeding;
using Ofertownia.Notifications.Templates;

DefaultTypeMap.MatchNamesWithUnderscores = true;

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

builder.Services.AddMassTransit(bus =>
{
    bus.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("notifications", false));
    bus.AddConsumer<ApplicationSubmittedConsumer>();
    bus.AddConsumer<OfferExpiredConsumer>();
    bus.UsingRabbitMq((context, rabbit) =>
    {
        var options = context.GetRequiredService<IConfiguration>()
            .GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>() ?? new RabbitMqOptions();
        rabbit.Host(options.Host, "/", host =>
        {
            host.Username(options.Username);
            host.Password(options.Password);
        });
        rabbit.ConfigureEndpoints(context);
    });
});

builder.Services.AddSingleton<TemplatesRepository>();
builder.Services.AddSingleton<TemplateRenderer>();
builder.Services.AddSingleton<NotificationLogRepository>();
builder.Services.AddScoped<NotificationSender>();

builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();

builder.Services.AddServiceClient<OffersClient>("Offers");
builder.Services.AddServiceClient<CandidatesClient>("Candidates");

builder.Services.Configure<SeedOptions>(builder.Configuration.GetSection(SeedOptions.SectionName));
builder.Services.AddSingleton<SeedLoader>();

builder.Services.AddScoped<HealthHandler>();
builder.Services.AddScoped<AdminNotificationsHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.Services.MigrateDatabase();
await app.Services.GetRequiredService<SeedLoader>().LoadAsync(app.Lifetime.ApplicationStopping);

app.MapHealthEndpoints();
app.MapAdminNotificationsEndpoints();

app.Run();

public partial class Program;
