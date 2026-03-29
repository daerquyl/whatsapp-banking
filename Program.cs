using BankingChatbotWebAPI.Middleware;
using BankingChatbotWebAPI.Services;
using BankingChatbotWebAPI.Services.Connector.Bank;
using BankingChatbotWebAPI.Services.Database;
using BankingChatbotWebAPI.Services.Gateways;
using BankingChatbotWebAPI.Services.MessageHandlers;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers;
using Google.Api;
using Hangfire;
using Hangfire.MemoryStorage;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) 
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    // Add services to the container.

    // Register Twilio service as a singleton
    builder.Services.AddSingleton<IWhatsappGatewaySettings, TwilioSettings>();

    // Add Database service
    var provider = builder.Configuration.GetSection("DatabaseSettings:Provider").Value;
    var connectionString = builder.Configuration.GetSection("DatabaseSettings:ConnectionString").Value;
    var connectionConfig = new SqlConnectionConfig(provider, connectionString);
    builder.Services.AddSingleton(typeof(IDatabaseService), sp => new DatabaseService(connectionConfig));

    // Register services for conversational engine
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, AccountBalanceHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, AccountHistoryHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, AccountInquiryHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, AccountRIBHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, ClaimHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, ClaimSimpleRequestHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, FormReturnHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, GreetingHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, PrincipalMenuHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionAmountHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionBeneficiaryAccountHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionBeneficiaryHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionBeneficiaryNameHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionConfirmationHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionNoBeneficiaryHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionReasonHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, TransactionRequestHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, ServiceHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, CardRequestHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, CardRequestConfirmationHandler>();
    builder.Services.AddSingleton<IStateBasedInternalComingMessageHandler, CardRequestDoneHandler>();

    builder.Services.AddSingleton<IIncomingMessageHandler, InternalIncomingMessageHandler>();
    builder.Services.AddSingleton<IConversationalEngine, ConversationalEngine>();

    // Register bank services
    builder.Services.AddSingleton<ICBSService, DummyBankConnector>();

    // Register HangFire services
    builder.Services.AddHangfire(config => config.UseMemoryStorage());
    builder.Services.AddHangfireServer();

    builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    }));

    builder.Services.AddControllers();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Use Serilog as the logging provider
    builder.Host.UseSerilog();

    var app = builder.Build();

    app.UseCors("CorsPolicy");

    //Configure Hangfire and schedule job
    app.UseHangfireDashboard();
    var messageHandler = app.Services.GetRequiredService<IIncomingMessageHandler>();
    RecurringJob.AddOrUpdate("Clean User sessions", () => messageHandler.CleanUpSessions(), "*/5 * * * *");

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    //app.UseHttpsRedirection();

    app.UseAuthorization();

    app.UseMiddleware<TwilioRestrictionMiddleware>();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start correctly.");
}
finally
{
    Log.CloseAndFlush();
}
