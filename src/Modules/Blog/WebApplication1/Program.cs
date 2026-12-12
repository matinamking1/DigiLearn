using Blog.Api.Storage.Infrastructure;
using Blog.Api.Storage.Interfaces;
using Blog.Api.Storage.Options;
using Blog.Api.Storage.Policies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddOptions<PostImageStorageOptions>()
    .BindConfiguration(PostImageStorageOptions.SectionName)
    .Validate(
        x => !string.IsNullOrWhiteSpace(x.DirectoryName),
        "Storage directory is required.")
    .Validate(
        x => x.MaxCoverImageSizeBytes > 0
             && x.MaxCardImageSizeBytes > 0
             && x.MaxOtherImageSizeBytes > 0,
        "Image size limits must be positive.")
    .Validate(
        x => x.AllowedExtensions is { Count: > 0 },
        "At least one image extension must be configured.")
    .ValidateOnStart();

builder.Services.AddSingleton<PostImagePolicy>();

builder.Services.AddScoped<
    IPostImageStorage,
    LocalPostImageStorage>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();