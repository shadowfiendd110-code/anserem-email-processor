using System.ComponentModel.DataAnnotations;

namespace Anserem.EmailProcessor.Api.Contracts;

/// <summary>
/// Запрос на обработку поля Copy.
/// </summary>
public sealed class ProcessEmailRequest
{
    /// <summary>
    /// Отправитель.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Основные получатели. Обязательное поле.
    /// </summary>
    [Required(ErrorMessage = "Field 'to' is required.")]
    public string To { get; init; } = string.Empty;

    /// <summary>
    /// Копия.
    /// </summary>
    public string? Copy { get; init; }

    /// <summary>
    /// Скрытая копия.
    /// </summary>
    public string? BlindCopy { get; init; }

    /// <summary>
    /// Тема письма.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Тело письма.
    /// </summary>
    public string? Body { get; init; }
}