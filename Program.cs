using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MyFirstApi;
using MyFirstApi.Services;

using System.IdentityModel.Tokens.Jwt;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IGameValidator, GameValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// configure aws for sqs and sns integration



// add services for sqs and sns integration
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());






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

