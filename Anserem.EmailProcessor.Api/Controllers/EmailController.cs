using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Anserem.EmailProcessor.Api.Contracts;
using Anserem.EmailProcessor.Core.Processing;
using Microsoft.AspNetCore.Mvc;

namespace Anserem.EmailProcessor.Api.Controllers;

/// <summary>
/// Контроллер обработки email-писем.
/// </summary>
[ApiController]
[Route("api/email")]
public sealed class EmailController : ControllerBase
{
    private readonly ICopyFieldProcessor _processor;

    /// <summary>
    /// Инициализирует контроллер обработчиком поля Copy.
    /// </summary>
    /// <param name="processor">Обработчик поля Copy.</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="processor"/> равен <c>null</c>.</exception>
    public EmailController(ICopyFieldProcessor processor)
    {
        _processor = processor ?? throw new ArgumentNullException(nameof(processor));
    }

    /// <summary>
    /// Обрабатывает поле Copy на основе To и Copy и возвращает обновлённое значение.
    /// </summary>
    /// <param name="request">Запрос с полями письма.</param>
    /// <returns>Ответ с обновлённым полем Copy.</returns>
    [HttpPost("process")]
    [ProducesResponseType(typeof(ProcessEmailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ProcessEmailResponse> Process([FromBody] ProcessEmailRequest request)
    {
        var updatedCopy = _processor.Process(request.To, request.Copy ?? string.Empty);
        return Ok(new ProcessEmailResponse(updatedCopy));
    }
}
