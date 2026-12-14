using System.Net;
using System.Net.Http.Json;
using Anserem.EmailProcessor.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Anserem.EmailProcessor.Api.Tests;

/// <summary>
/// Интеграционные тесты HTTP-эндпоинта обработки поля Copy.
/// </summary>
public sealed class EmailControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    /// <summary>
    /// Инициализирует тестовый HTTP-клиент поверх приложения в памяти.
    /// </summary>
    /// <param name="factory">Фабрика веб-приложения.</param>
    public EmailControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Проверяет, что при наличии домена без исключений в Copy добавляется адрес для подстановки.
    /// </summary>
    [Fact]
    public async Task Process_AddsSubstitution_WhenDomainPresentWithoutExclusion()
    {
        var request = new ProcessEmailRequest
        {
            To = "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            Copy = "f.patit@buisness.com"
        };

        var response = await _client.PostAsJsonAsync("/api/email/process", request);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ProcessEmailResponse>();

        Assert.NotNull(body);
        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com", body!.Copy);
    }

    /// <summary>
    /// Проверяет, что при наличии исключения подстановка не выполняется.
    /// </summary>
    [Fact]
    public async Task Process_DoesNotAddSubstitution_WhenExclusionPresent()
    {
        var request = new ProcessEmailRequest
        {
            To = "t.kogni@acl.com",
            Copy = "i.ivanov@tbank.ru"
        };

        var response = await _client.PostAsJsonAsync("/api/email/process", request);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ProcessEmailResponse>();

        Assert.NotNull(body);
        Assert.Equal("i.ivanov@tbank.ru", body!.Copy);
    }

    /// <summary>
    /// Проверяет, что при наличии исключения адреса для подстановки удаляются из Copy.
    /// </summary>
    [Fact]
    public async Task Process_RemovesSubstitutions_WhenExclusionPresent()
    {
        var request = new ProcessEmailRequest
        {
            To = "t.kogni@acl.com; i.ivanov@tbank.ru",
            Copy = "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"
        };

        var response = await _client.PostAsJsonAsync("/api/email/process", request);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ProcessEmailResponse>();

        Assert.NotNull(body);
        Assert.Equal("e.gras@tbank.ru", body!.Copy);
    }

    /// <summary>
    /// Проверяет, что при отсутствии доменов из списка поле Copy не меняется.
    /// </summary>
    [Fact]
    public async Task Process_DoesNotChangeCopy_WhenNoDomainMatches()
    {
        var request = new ProcessEmailRequest
        {
            To = "z.xcy@email.com",
            Copy = "p.rivet@email.com"
        };

        var response = await _client.PostAsJsonAsync("/api/email/process", request);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ProcessEmailResponse>();

        Assert.NotNull(body);
        Assert.Equal("p.rivet@email.com", body!.Copy);
    }

    /// <summary>
    /// Проверяет, что отсутствие обязательного поля To возвращает 400.
    /// </summary>
    [Fact]
    public async Task Process_ReturnsBadRequest_WhenToIsMissing()
    {
        var response = await _client.PostAsJsonAsync("/api/email/process", new { copy = "p.rivet@email.com" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Проверяет, что health-check возвращает 200 и содержит статус "ok".
    /// </summary>
    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("ok", content);
    }
}