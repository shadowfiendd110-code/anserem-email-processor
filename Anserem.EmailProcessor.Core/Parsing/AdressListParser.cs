using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Anserem.EmailProcessor.Core.Models;

namespace Anserem.EmailProcessor.Core.Parsing;

/// <summary>
/// Парсинг и форматирование поля со списком адресов.
/// Формат списка: "a@b.com; c@d.com" (без завершающей точки с запятой).
/// Одиночный адрес выводится без пробелов и разделителей.
/// </summary>
public static class AddressListParser
{
    /// <summary>
    /// Разбирает строку со списком адресов, разделённых символом ';'.
    /// Пустые элементы и элементы без '@' пропускаются.
    /// </summary>
    /// <param name="field">Строка со списком адресов (может быть <c>null</c> или пустой).</param>
    /// <returns>Список разобранных <see cref="EmailAddress"/>.</returns>
    /// <exception cref="FormatException">Если элемент содержит '@', но адрес некорректен.</exception>
    public static IReadOnlyList<EmailAddress> Parse(string? field)
    {
        if (string.IsNullOrWhiteSpace(field))
            return Array.Empty<EmailAddress>();

        var result = new List<EmailAddress>();

        foreach (var part in field.Split(
                     ';',
                     StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (string.IsNullOrWhiteSpace(part))
                continue;

            if (!part.Contains('@'))
                continue;

            result.Add(EmailAddress.Parse(part));
        }

        return result;
    }

    /// <summary>
    /// Форматирует список адресов в строку. Один адрес выводится без разделителей,
    /// несколько — через "; ". Пустой список даёт пустую строку.
    /// </summary>
    /// <param name="addresses">Список адресов.</param>
    /// <returns>Строковое представление списка адресов.</returns>
    public static string Format(IReadOnlyList<EmailAddress> addresses)
    {
        if (addresses.Count == 0)
            return string.Empty;

        return string.Join("; ", addresses.Select(a => a.FullAddress));
    }
}
