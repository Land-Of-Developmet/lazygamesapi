using Asp.Versioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi("v1", options => {
    options.AddDocumentTransformer((document, context, cancellationToken) => {
        document.Info.Title = "LazyGames API - v1";
        document.Info.Description = "Choose Version: [Version 1.0 (Active)](/scalar/v1) | [Version 2.0](/scalar/v2)";
        return Task.CompletedTask;
    });
    options.ShouldInclude = (description) => description.GroupName == "v1";
});

builder.Services.AddOpenApi("v2", options => {
    options.AddDocumentTransformer((document, context, cancellationToken) => {
        document.Info.Title = "LazyGames API - v2";
          document.Info.Description = "Choose Version: [Version 1.0](/scalar/v1) | [Version 2.0 (Active)](/scalar/v2)";
        return Task.CompletedTask;
    });
    options.ShouldInclude = (description) => description.GroupName == "v2";
});

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("LazyGames API Explorer")
               .WithTheme(ScalarTheme.DeepSpace)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();