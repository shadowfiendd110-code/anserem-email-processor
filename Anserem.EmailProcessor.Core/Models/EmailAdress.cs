using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anserem.EmailProcessor.Core.Models;

/// <summary>
/// Value object почтового адреса. Локальная часть и домен нормализуются к нижнему регистру
/// для корректного регистронезависимого сравнения.
/// </summary>
/// <param name="LocalPart">Локальная часть адреса (до '@') в нижнем регистре.</param>
/// <param name="Domain">Домен адреса (после '@') в нижнем регистре.</param>
public sealed record EmailAddress(string LocalPart, string Domain)
{
    /// <summary>
    /// Полный адрес в формате "local@domain".
    /// </summary>
    public string FullAddress => $"{LocalPart}@{Domain}";

    /// <summary>
    /// Разбирает строку в <see cref="EmailAddress"/>, обрезает пробелы и приводит части к нижнему регистру.
    /// </summary>
    /// <param name="raw">Строка с адресом.</param>
    /// <returns>Нормализованный <see cref="EmailAddress"/>.</returns>
    /// <exception cref="FormatException">Если строка пустая или не содержит корректного адреса.</exception>
    public static EmailAddress Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new FormatException("Email address is empty.");

        var trimmed = raw.Trim();
        var at = trimmed.LastIndexOf('@');

        if (at <= 0 || at == trimmed.Length - 1)
            throw new FormatException($"Invalid email address: '{raw}'.");

        var local = trimmed[..at].Trim();
        var domain = trimmed[(at + 1)..].Trim();

        if (local.Length == 0 || domain.Length == 0)
            throw new FormatException($"Invalid email address: '{raw}'.");

        return new EmailAddress(local.ToLowerInvariant(), domain.ToLowerInvariant());
    }

    /// <summary>
    /// Возвращает полный адрес в формате "local@domain".
    /// </summary>
    /// <returns>Строковое представление адреса.</returns>
    public override string ToString() => FullAddress;
}