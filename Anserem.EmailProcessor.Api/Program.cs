using Anserem.EmailProcessor.Core.Processing;
using Anserem.EmailProcessor.Core.Rules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ruleOptions = builder.Configuration
    .GetSection("Rules")
    .Get<RuleOptions>() ?? new RuleOptions();

var rules = ruleOptions.ToDomainRules();

builder.Services.AddSingleton<IRuleProvider>(new RuleProvider(rules));
builder.Services.AddScoped<ICopyFieldProcessor, CopyFieldProcessor>();

var app = builder.Build();

app.UseExceptionHandler("/error");
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

/// <summary>
/// Точка входа приложения. Объявлена как partial для интеграционных тестов
/// через <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program { }