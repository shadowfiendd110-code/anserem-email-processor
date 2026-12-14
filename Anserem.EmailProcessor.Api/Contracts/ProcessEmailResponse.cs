namespace Anserem.EmailProcessor.Api.Contracts;

/// <summary>
/// Ответ с обработанным полем Copy.
/// </summary>
/// <param name="Copy">Обновлённое значение поля Copy.</param>
public sealed record ProcessEmailResponse(string Copy);