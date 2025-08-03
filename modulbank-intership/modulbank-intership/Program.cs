using FluentValidation;
using MediatR;
using MediatR.Extensions.FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using ModulBankIntership.Features.Wallets.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;
using ModulBankIntership.Features.Services;
using ModulBankIntership.Features.Services.DbContext;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

builder.Services.AddSingleton<IWalletDbContext, WalletDbContext>();
builder.Services.AddSingleton<IOwnerValidatioService, OwnerValidationService>();
builder.Services.AddSingleton<ICurrencyValidationService, CurrencyValidationService>();
builder.Services.AddSingleton<ITransactionDbContext, TransactionDbContext>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseAuthorization();

app.MapControllers();

app.Run();
