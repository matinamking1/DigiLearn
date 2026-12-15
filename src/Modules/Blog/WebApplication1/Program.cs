using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;
using Blog.Api.Repositories.Interfaces.Common;
using Blog.Api.Services.Admin.Implementations;
using Blog.Api.Services.Admin.Interfaces;
using Blog.Api.Storage.Infrastructure;
using Blog.Api.Storage.Interfaces;
using Blog.Api.Storage.Options;
using Blog.Api.Storage.Policies;
using Blog.Api.Validation.Posts;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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

var connectionString = builder.Configuration
    .GetConnectionString("BlogDb")
    ?? throw new InvalidOperationException(
        "Blog database connection string is not configured.");

builder.Services.AddValidatorsFromAssemblyContaining<
    CreatePostRequestValidator>();

// Repositories
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// Unit Of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IPostService, PostService>();

builder.Services.AddSingleton<PostImagePolicy>();

builder.Services.AddScoped<
    IPostImageStorage,
    LocalPostImageStorage>();

builder.Services.AddDbContext<BlogDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddSingleton<PostImagePolicy>();

builder.Services.AddScoped<
    IPostImageStorage,
    LocalPostImageStorage>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Blog API v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();