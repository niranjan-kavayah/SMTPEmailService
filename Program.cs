using SMTPAPIApplicationTest.Interfaces;
using SMTPAPIApplicationTest.Models;
using SMTPAPIApplicationTest.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetSection("Smtp"));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   
}

app.MapOpenApi();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
