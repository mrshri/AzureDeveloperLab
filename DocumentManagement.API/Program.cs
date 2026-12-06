using Azure.Storage.Blobs;
using DocumentManagement.Application.Interfaces;
using DocumentManagement.Infrastructure.Configuration;
using DocumentManagement.Infrastructure.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Strongly typed storage configuration
builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(
        AzureStorageOptions.SectionName))
    .Configure(options =>
    {
        options.ConnectionString =
            builder.Configuration.GetConnectionString("AzureStorage")
            ?? options.ConnectionString;
    })
    .Validate(
        options => options.AuthenticationMode switch
        {
            StorageAuthenticationMode.ConnectionString =>
            !string.IsNullOrWhiteSpace(
                options.ConnectionString),
            StorageAuthenticationMode.ManagedIdentity =>
            Uri.TryCreate(
              options.ServiceUri,
                    UriKind.Absolute,
                    out var uri)
                && uri.Scheme == Uri.UriSchemeHttps,

            _ => false
        },
        "Invalid Azure Storage authentication configuration."
        )
    .ValidateOnStart();

// Register BlobServiceClient as Singleton
builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<
        Microsoft.Extensions.Options.IOptions<AzureStorageOptions>>()
        .Value;

    return new BlobServiceClient(options.ConnectionString);
});

// Register storage implementation
builder.Services.AddScoped<
    IFileStorageService,
    AzureBlobStorageService>();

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
