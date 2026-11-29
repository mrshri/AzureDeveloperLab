using Azure.Storage.Blobs;
using DocumentManagement.Application.Interfaces;
using DocumentManagement.Infrastructure.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var storageConnectionString =
    builder.Configuration.GetConnectionString("AzureStorage")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:AzureStorage is not configured.");

builder.Services.AddSingleton(new BlobServiceClient(storageConnectionString));
builder.Services.AddScoped<IFileStorageService, AzureBlobStorageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
