using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.CommandServices;

using SumaqAgro.Platform.Certification.Application.Internal.QueryServices;
using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Repositories;

using SumaqAgro.Platform.Certification.Infrastructure.Documents;
using SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Infrastructure.Monitoring.AgroMonitoring.Services;
using SumaqAgro.Platform.Crop.Infrastructure.Background;
using SumaqAgro.Platform.Crop.Application.Internal.Background;
using SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Farming.Application.Acl;
using SumaqAgro.Platform.Farming.Application.CommandServices;
using SumaqAgro.Platform.Farming.Application.Internal.CommandServices;
using SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Farming.Infrastructure.Monitoring.AgroMonitoring.Services;
using SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Farming.Interfaces.Acl;
using SumaqAgro.Platform.Iam.Application.Acl;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Application.Internal.QueryServices;
using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Iam.Infrastructure.Email;
using SumaqAgro.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;
using SumaqAgro.Platform.Iam.Infrastructure.Email.Brevo.Services;
using SumaqAgro.Platform.Iam.Infrastructure.Email.Configuration;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Recovery;
using SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Services;
using SumaqAgro.Platform.Iam.Interfaces.Acl;
using SumaqAgro.Platform.Iam.Resources;
using SumaqAgro.Platform.Profiles.Application.Acl;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Application.Internal.QueryServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;
using SumaqAgro.Platform.Profiles.Resources;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Email;
using SumaqAgro.Platform.Shared.Infrastructure.Email.Brevo.Services;
using SumaqAgro.Platform.Shared.Infrastructure.Email.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Interfaces.AspNetCore.OpenApi;
using SumaqAgro.Platform.Shared.Infrastructure.Mediator.Cortex.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Pipeline.Middleware.Components;
using SumaqAgro.Platform.Shared.Resources;
using SumaqAgro.Platform.Shared.Resources.Errors;
using SumaqAgro.Platform.Subscriptions.Application.Acl;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Configuration;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Services;
using SumaqAgro.Platform.Subscriptions.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Subscriptions.Application.Internal.QueryServices;
using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
using ProblemDetailsFactory = SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);
// Accept the environment settings shared with the Open Source deployment.
var emailOverrides = new Dictionary<string, string?>();
void MapEmailSetting(string key, string? value)
{
    if (!string.IsNullOrWhiteSpace(value) &&
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key.Replace(":", "__"))))
        emailOverrides[key] = value;
}
var recoveryEnabled = builder.Configuration["PASSWORD_RESET_EMAIL_ENABLED"];
MapEmailSetting("Iam:PasswordRecovery:Enabled", recoveryEnabled);
MapEmailSetting("Notifications:Email:Enabled", builder.Configuration["EMAIL_NOTIFICATIONS_ENABLED"] ?? recoveryEnabled);
MapEmailSetting("Iam:PasswordRecovery:ResetUrl", builder.Configuration["PASSWORD_RESET_FRONTEND_URL"]);
foreach (var section in new[] { "Iam:PasswordRecovery:Brevo", "Notifications:Email:Brevo" })
{
    MapEmailSetting(section + ":ApiKey", builder.Configuration["BREVO_API_KEY"]);
    MapEmailSetting(section + ":SenderEmail", builder.Configuration["BREVO_SENDER_EMAIL"]);
}
MapEmailSetting("Notifications:Email:Brevo:SenderName", builder.Configuration["BREVO_SENDER_NAME"]);
builder.Configuration.AddInMemoryCollection(emailOverrides);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
    {
        options.Conventions.Add(new KebabCaseRouteNamingConvention());
        options.Filters.Add(new SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes.AuthorizeAttribute());
        options.Conventions.Add(new SumaqAgro.Platform.Subscriptions.Infrastructure.Interfaces.AspNetCore.Configuration.DemoPaymentsConvention(
            builder.Configuration.GetValue("Subscriptions:DemoPayments:Enabled", false)));
    })
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            type.Namespace?.StartsWith("SumaqAgro.Platform.Iam.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                ? factory.Create(typeof(IamMessages))
                : type.Namespace?.StartsWith("SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                ? factory.Create(typeof(ProfilesMessages))
                : type.Namespace?.StartsWith("SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                    ? factory.Create(typeof(SumaqAgro.Platform.Subscriptions.Resources.SubscriptionsMessages))
                    : type.Namespace?.StartsWith("SumaqAgro.Platform.Farming.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                        ? factory.Create(typeof(SumaqAgro.Platform.Farming.Resources.FarmingMessages))
                        : type.Namespace?.StartsWith("SumaqAgro.Platform.Crop.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                            ? factory.Create(typeof(SumaqAgro.Platform.Crop.Resources.CropMessages))
                            : type.Namespace?.Contains("Certification.Interfaces.Rest") == true
                            ? factory.Create(typeof(SumaqAgro.Platform.Certification.Resources.CertificationMessages))
                            : factory.Create(type));

// Add ProblemDetails and ExceptionHandler services
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Add CORS Policy
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy", policy =>
    {
        if (allowedOrigins.Length > 0)
            policy.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
        else
            policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// Add Database Connection

// Configure Database Context and route EF logs through the app logger pipeline.
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddLocalization();

// Explicitly register IStringLocalizer for the shared and per context message catalogs
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<IamMessages>, StringLocalizer<IamMessages>>();
builder.Services.AddSingleton<IStringLocalizer<ProfilesMessages>, StringLocalizer<ProfilesMessages>>();
builder.Services.AddSingleton<IStringLocalizer<SumaqAgro.Platform.Crop.Resources.CropMessages>, StringLocalizer<SumaqAgro.Platform.Crop.Resources.CropMessages>>();
builder.Services.AddSingleton<IStringLocalizer<SumaqAgro.Platform.Subscriptions.Resources.SubscriptionsMessages>, StringLocalizer<SumaqAgro.Platform.Subscriptions.Resources.SubscriptionsMessages>>();

// Register the custom ProblemDetailsFactory
builder.Services.AddSingleton<ProblemDetailsFactory>();

// OpenAPI / Scalar documentation
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<BearerOperationTransformer>();
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "SumaqAgro API";
        return Task.CompletedTask;
    });
});

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IAfterCommitActions, AfterCommitActions>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Configure<EmailNotificationSettings>(builder.Configuration.GetSection("Notifications:Email"));
if (builder.Configuration.GetValue<bool>("Notifications:Email:Enabled"))
    builder.Services.AddHttpClient<IEmailSender, BrevoEmailSender>(client =>
    {
        client.BaseAddress = new Uri("https://api.brevo.com/");
        client.Timeout = TimeSpan.FromSeconds(10);
    }).RemoveAllLoggers();
else
    builder.Services.AddScoped<IEmailSender, DisabledEmailSender>();

// IAM Bounded Context Injection Configuration

// TokenSettings Configuration
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IRoleCommandService, RoleCommandService>();
builder.Services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<IPasswordResetTokenCodec, SecurePasswordResetTokenCodec>();
builder.Services.AddScoped<IInitialProfiles, InitialProfiles>();
builder.Services.AddScoped<IIamContextFacade, IamContextFacade>();
builder.Services.Configure<PasswordRecoverySettings>(builder.Configuration.GetSection("Iam:PasswordRecovery"));
if (builder.Configuration.GetValue<bool>("Iam:PasswordRecovery:Enabled"))
    builder.Services.AddHttpClient<IPasswordResetEmail, BrevoPasswordResetEmail>(client =>
    {
        client.BaseAddress = new Uri("https://api.brevo.com/");
        client.Timeout = TimeSpan.FromSeconds(8);
    }).RemoveAllLoggers();
else
    builder.Services.AddScoped<IPasswordResetEmail, DisabledPasswordResetEmail>();
builder.Services.AddHostedService<ApplicationReadyEventHandler>();

// Profiles Bounded Context Injection Configuration
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<ICooperativeRepository, CooperativeRepository>();
builder.Services.AddScoped<IAgronomistAssignmentRepository, AgronomistAssignmentRepository>();
builder.Services.AddScoped<IProfileCommandService, ProfileCommandService>();
builder.Services.AddScoped<ICooperativeCommandService, CooperativeCommandService>();
builder.Services.AddScoped<IAgronomistAssignmentCommandService, AgronomistAssignmentCommandService>();
builder.Services.AddScoped<IProfileQueryService, ProfileQueryService>();
builder.Services.AddScoped<ICooperativeQueryService, CooperativeQueryService>();
builder.Services.AddScoped<IAgronomistAssignmentQueryService, AgronomistAssignmentQueryService>();
builder.Services.AddScoped<IAdvisorPlotQuota, SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices.AdvisorPlotQuota>();
builder.Services.AddScoped<SumaqAgro.Platform.Profiles.Interfaces.Rest.CooperativeAccess>();
builder.Services.AddScoped<SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices.IExternalIamService, SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices.ExternalIamService>();
builder.Services.AddScoped<SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices.IExternalFarmingService, SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices.ExternalFarmingService>();
builder.Services.AddScoped<ICooperativeMemberQuota, CooperativeMemberQuota>();
builder.Services.AddScoped<IProfilesContextFacade, ProfilesContextFacade>();

// Subscriptions Bounded Context Injection Configuration
builder.Services.Configure<MercadoPagoSettings>(builder.Configuration.GetSection("Payments:MercadoPago"));
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPlanCommandService, PlanCommandService>();
builder.Services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
builder.Services.AddScoped<IPlanQueryService, PlanQueryService>();
builder.Services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();
builder.Services.AddScoped<IPaymentQueryService, PaymentQueryService>();
builder.Services.AddHttpClient<IPaymentGateway, MercadoPagoPaymentGateway>(client =>
{
    var baseUrl = builder.Configuration["Payments:MercadoPago:BaseUrl"] ?? "https://api.mercadopago.com";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false }).RemoveAllLoggers();
builder.Services.AddScoped<ISubscriptionsContextFacade, SubscriptionsContextFacade>();
builder.Services.AddHostedService<PlanCatalogReadyEventHandler>();

// Farming Bounded Context Injection Configuration
builder.Services.AddScoped<IFieldPlotRepository, FieldPlotRepository>();
builder.Services.AddScoped<IFieldPlotCommandService, FieldPlotCommandService>();
builder.Services.AddScoped<IFieldPlotQueryService, FieldPlotQueryService>();
builder.Services.AddScoped<ICropCampaignRepository, CropCampaignRepository>();
builder.Services.AddScoped<ICropCampaignCommandService, CropCampaignCommandService>();
builder.Services.AddScoped<ICropCampaignQueryService, CropCampaignQueryService>();
builder.Services.AddScoped<ICampaignLedgerRepository, CampaignLedgerRepository>();
builder.Services.AddScoped<ICampaignLedgerCommandService, CampaignLedgerCommandService>();
builder.Services.AddScoped<ICampaignLedgerQueryService, CampaignLedgerQueryService>();
builder.Services.AddScoped<SumaqAgro.Platform.Farming.Application.Internal.OutboundServices.IExternalProfilesService, SumaqAgro.Platform.Farming.Application.Internal.OutboundServices.ExternalProfilesService>();
builder.Services.AddScoped<SumaqAgro.Platform.Farming.Application.Internal.OutboundServices.IExternalSubscriptionsService, SumaqAgro.Platform.Farming.Application.Internal.OutboundServices.ExternalSubscriptionsService>();
builder.Services.AddHttpClient<IPolygonMonitoring, PolygonMonitoring>(client =>
{
    var baseUrl = builder.Configuration["AgroMonitoring:BaseUrl"] ?? "https://api.agromonitoring.com/agro/1.0/";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(10);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false }).RemoveAllLoggers();
builder.Services.AddScoped<FarmingContextFacade>();
builder.Services.AddScoped<IFieldPlotFacade>(sp => sp.GetRequiredService<FarmingContextFacade>());
builder.Services.AddScoped<IFarmingContextFacade>(sp => sp.GetRequiredService<FarmingContextFacade>());

// Crop Bounded Context Injection Configuration
builder.Services.AddScoped<IPestReportRepository, PestReportRepository>();
builder.Services.AddScoped<IPestReportCommandService, PestReportCommandService>();
builder.Services.AddScoped<IPestReportQueryService, PestReportQueryService>();
builder.Services.AddScoped<IFieldInspectionRepository, FieldInspectionRepository>();
builder.Services.AddScoped<IFieldInspectionCommandService, FieldInspectionCommandService>();
builder.Services.AddScoped<IFieldInspectionQueryService, FieldInspectionQueryService>();
builder.Services.AddScoped<ITechnicalPrescriptionRepository, TechnicalPrescriptionRepository>();
builder.Services.AddScoped<ITechnicalPrescriptionCommandService, TechnicalPrescriptionCommandService>();
builder.Services.AddScoped<ITechnicalPrescriptionQueryService, TechnicalPrescriptionQueryService>();
builder.Services.AddScoped<IRegionalBulletinRepository, RegionalBulletinRepository>();
builder.Services.AddScoped<IRegionalBulletinCommandService, RegionalBulletinCommandService>();
builder.Services.AddScoped<IRegionalBulletinQueryService, RegionalBulletinQueryService>();
builder.Services.AddScoped<ISatelliteObservationRepository, SatelliteObservationRepository>();
builder.Services.AddScoped<ISatelliteObservationCommandService, SatelliteObservationCommandService>();
builder.Services.AddScoped<ISatelliteObservationQueryService, SatelliteObservationQueryService>();
builder.Services.AddScoped<IClimateForecastRepository, ClimateForecastRepository>();
builder.Services.AddScoped<IClimateForecastCommandService, ClimateForecastCommandService>();
builder.Services.AddScoped<IClimateForecastQueryService, ClimateForecastQueryService>();
builder.Services.AddScoped<IAgroclimaticAlertRepository, AgroclimaticAlertRepository>();
builder.Services.AddScoped<IAgroclimaticAlertCommandService, AgroclimaticAlertCommandService>();
builder.Services.AddScoped<IAgroclimaticAlertQueryService, AgroclimaticAlertQueryService>();
builder.Services.AddScoped<SumaqAgro.Platform.Crop.Application.Internal.OutboundServices.IExternalFarmingService, SumaqAgro.Platform.Crop.Application.Internal.OutboundServices.ExternalFarmingService>();
builder.Services.AddScoped<SumaqAgro.Platform.Crop.Application.Internal.OutboundServices.IExternalIamService, SumaqAgro.Platform.Crop.Application.Internal.OutboundServices.ExternalIamService>();
builder.Services.AddScoped<IProducerPlotAccess, ProducerPlotAccess>();
builder.Services.AddScoped<ISatelliteRasterQueryService, SatelliteRasterQueryService>();
builder.Services.AddSingleton<SatelliteRasterSceneCache>();
builder.Services.AddHttpClient<ISatelliteRaster, AgroMonitoringSatelliteRaster>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AgroMonitoring:BaseUrl"]
        ?? "https://api.agromonitoring.com/agro/1.0/");
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddHttpClient<ISatelliteImagery, AgroMonitoringSatelliteImagery>(client =>
{
    var baseUrl=builder.Configuration["AgroMonitoring:BaseUrl"] ?? "https://api.agromonitoring.com/agro/1.0/";
    client.BaseAddress=new Uri(baseUrl.TrimEnd('/')+"/"); client.Timeout=TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect=false }).RemoveAllLoggers();
builder.Services.AddHttpClient<IWeatherForecasting, AgroMonitoringWeatherForecast>(client =>
{
    var baseUrl=builder.Configuration["AgroMonitoring:BaseUrl"] ?? "https://api.agromonitoring.com/agro/1.0/";
    client.BaseAddress=new Uri(baseUrl.TrimEnd('/')+"/"); client.Timeout=TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect=false }).RemoveAllLoggers();
builder.Services.AddSingleton<ISatelliteImportQueue, SatelliteImportQueue>();
builder.Services.AddScoped<SatelliteImportJobProcessor>();
builder.Services.AddHostedService<SatelliteImportWorker>();

// Certification Bounded Context Injection Configuration
builder.Services.AddScoped<IHarvestBatchRepository, HarvestBatchRepository>();
builder.Services.AddScoped<IQualityCertificateRepository, QualityCertificateRepository>();
builder.Services.AddScoped<IHarvestBatchCommandService, HarvestBatchCommandService>();
builder.Services.AddScoped<IQualityCertificateCommandService, QualityCertificateCommandService>();
builder.Services.AddScoped<IHarvestCertificationQueryService, HarvestCertificationQueryService>();
builder.Services.AddScoped<SumaqAgro.Platform.Certification.Application.Internal.OutboundServices.IExternalProfilesService, SumaqAgro.Platform.Certification.Infrastructure.Acl.ExternalProfilesService>();
builder.Services.AddScoped<SumaqAgro.Platform.Certification.Application.Internal.OutboundServices.IExternalFarmingService, SumaqAgro.Platform.Certification.Infrastructure.Acl.ExternalFarmingService>();
builder.Services.AddScoped<SumaqAgro.Platform.Certification.Interfaces.Rest.CertificationAccess>();
builder.Services.AddSingleton<CertificatePdf>();

// Mediator Configuration

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    [typeof(Program)]);

var app = builder.Build();

// Apply pending migrations on startup (safe to call even when schema is up to date)
if ((app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:ApplyMigrations")) &&
    !string.IsNullOrWhiteSpace(app.Configuration.GetConnectionString("DefaultConnection")))
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Apply CORS Policy
app.UseCors("AllowAllPolicy");

// Add Authorization Middleware to Pipeline
app.UseRequestAuthorization();

app.MapControllers();

app.Run();
