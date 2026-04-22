using Amazon.SimpleEmailV2;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.Sqlite; // <-- ADDED: Required for SqliteConnection
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyFirstApi;
using MyFirstApi.Consumers;
using MyFirstApi.Data;
using MyFirstApi.Services;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


//add email service
builder.Services.AddTransient<IEmailService, SesEmailService>();

builder.Services.AddAWSService<IAmazonSimpleEmailServiceV2>();



// --- SQLITE IN-MEMORY SETUP ---

// 2. Register the DbContext to use this specific open connection.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=temp.db"));
// ------------------------------

// configure services for mass transit and amaxon sqs and sns integration
builder.Services.AddMassTransit(x =>
{
    //register consumers
    x.AddConsumer<PaymentConsumer>();
    x.AddConsumer<EmailConsumer>();

    x.UsingAmazonSqs((context, cfg) =>
    {
        cfg.Host("us-east-2", h => { });

        cfg.ReceiveEndpoint("payment-queue", e =>
        {
            e.ConfigureConsumer<PaymentConsumer>(context);
        });
        cfg.ReceiveEndpoint("email-queue", e =>
        {
            e.ConfigureConsumer<EmailConsumer>(context);
        });
    });
});

string region = "us-east-2"; 
string userPoolId = "us-east-2_0agldEJ8V";
string cognitoAuthority = $"https://cognito-idp.{region}.amazonaws.com/{userPoolId}";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = cognitoAuthority;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = true,
            ValidIssuer = cognitoAuthority,
            ValidateLifetime = true,
            RoleClaimType = "cognito:groups",
            NameClaimType = "username"
        };
    });

builder.Services.AddAuthorization();

// This prevents the mapping of "sub" to the long XML schema URL
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();


var app = builder.Build();

// --- CREATE TABLES IN RAM ---
// 3. Ensure the tables are physically created in memory as soon as the app starts.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}
// ----------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();   
app.UseAuthorization();

// app.UseHttpsRedirection();

app.MapControllers();
app.Run();