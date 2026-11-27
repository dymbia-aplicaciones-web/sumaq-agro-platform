using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Certification.Application.Internal.QueryServices;
using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Certification.Infrastructure.Acl;
using SumaqAgro.Platform.Certification.Infrastructure.Documents;
using SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Infrastructure.Acl;
using SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Farming.Application.Acl;
using SumaqAgro.Platform.Farming.Application.CommandServices;
using SumaqAgro.Platform.Farming.Application.Internal.CommandServices;
using SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Farming.Infrastructure.Acl;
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
using SumaqAgro.Platform.Profiles.Infrastructure.Acl;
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

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
    {
        options.Conventions.Add(new KebabCaseRouteNamingConvention());
        options.Filters.Add(new SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes.AuthorizeAttribute());
    })
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            type.Namespace?.StartsWith("SumaqAgro.Platform.Iam.Interfaces.Rest.Resources", StringComparison.Ordinal) == true
                ? factory.Create(typeof(IamMessages))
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
builder.Services.AddScoped<IAdvisorPlotQuota, AdvisorPlotQuota>();
builder.Services.AddScoped<IProducerPlots, ProducerPlots>();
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
}).RemoveAllLoggers();
builder.Services.AddScoped<ISubscriptionsContextFacade, SubscriptionsContextFacade>();
builder.Services.AddHostedService<PlanCatalogReadyEventHandler>();

// Farming Bounded Context Injection Configuration
builder.Services.AddScoped<IFarmingRepository, FarmingRepository>();
builder.Services.AddScoped<IFarmingCommandService, FarmingCommandService>();
builder.Services.AddScoped<IFarmingQueryService, FarmingQueryService>();
builder.Services.AddHttpClient<IPolygonMonitoring, PolygonMonitoring>(client =>
{
    var baseUrl = builder.Configuration["AgroMonitoring:BaseUrl"] ?? "https://api.agromonitoring.com/agro/1.0/";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(10);
}).RemoveAllLoggers();
builder.Services.AddScoped<IFieldPlotFacade, FieldPlotFacade>();

// Crop Bounded Context Injection Configuration
builder.Services.AddScoped<ICropRepository, CropRepository>();
builder.Services.AddScoped<ICropCommandService, CropCommandService>();
builder.Services.AddScoped<ICropMonitoringService, CropMonitoringService>();
builder.Services.AddScoped<ISatelliteObservationCommandService, SatelliteObservationCommandService>();
builder.Services.AddScoped<ICropQueryService, CropQueryService>();
builder.Services.AddScoped<ICropAccounts, CropAccounts>();
builder.Services.AddScoped<IMonitoringPlots, FarmingMonitoringPlots>();
builder.Services.AddHttpClient<ISatelliteImagery, AgroMonitoringSatelliteImagery>(client =>
{
    var baseUrl = builder.Configuration["AgroMonitoring:BaseUrl"] ?? "https://api.agromonitoring.com/agro/1.0/";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
    .RemoveAllLoggers();

// Certification Bounded Context Injection Configuration
builder.Services.AddScoped<ICertificationRepository, CertificationRepository>();
builder.Services.AddScoped<ICertificationService, CertificationService>();
builder.Services.AddScoped<ICertificationQueryService, CertificationQueryService>();
builder.Services.AddScoped<ITraceabilityQueryService, TraceabilityQueryService>();
builder.Services.AddScoped<ICooperativeMembership, CooperativeMembership>();
builder.Services.AddScoped<ITraceabilityPlots, FarmingTraceabilityPlots>();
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
