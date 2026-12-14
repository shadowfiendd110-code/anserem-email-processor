using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Anserem.EmailProcessor.Core.Models;
using Anserem.EmailProcessor.Core.Parsing;
using Anserem.EmailProcessor.Core.Rules;

namespace Anserem.EmailProcessor.Core.Processing;

/// <summary>
/// Реализация бизнес-логики обработки поля Copy.
/// </summary>
public sealed class CopyFieldProcessor : ICopyFieldProcessor
{
    private readonly IRuleProvider _ruleProvider;

    /// <summary>
    /// Инициализирует обработчик провайдером доменных правил.
    /// </summary>
    /// <param name="ruleProvider">Провайдер правил.</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="ruleProvider"/> равен <c>null</c>.</exception>
    public CopyFieldProcessor(IRuleProvider ruleProvider)
    {
        _ruleProvider = ruleProvider ?? throw new ArgumentNullException(nameof(ruleProvider));
    }

    /// <summary>
    /// Обрабатывает поле Copy на основе To и Copy в соответствии с бизнес-правилами:
    /// добавляет адреса для подстановки при наличии домена без исключений,
    /// удаляет адреса для подстановки при наличии исключения, не дублирует адреса.
    /// </summary>
    /// <param name="toField">Строка поля To.</param>
    /// <param name="copyField">Строка поля Copy.</param>
    /// <returns>Обновлённое и отформатированное значение поля Copy.</returns>
    public string Process(string toField, string copyField)
    {
        var to = AddressListParser.Parse(toField);
        var copy = AddressListParser.Parse(copyField).ToList();

        var all = new HashSet<string>(
            to.Concat(copy).Select(a => a.FullAddress),
            StringComparer.OrdinalIgnoreCase);

        foreach (var rule in _ruleProvider.GetRules())
        {
            var domainPresent = to.Concat(copy).Any(a =>
                string.Equals(a.Domain, rule.Domain, StringComparison.OrdinalIgnoreCase));

            if (!domainPresent)
                continue;

            var exclusionPresent = to.Concat(copy).Any(a =>
                rule.Exclusions.Contains(a.FullAddress));

            if (exclusionPresent)
            {
                copy.RemoveAll(a => rule.Substitutions.Contains(a.FullAddress));
            }
            else
            {
                foreach (var substitution in rule.Substitutions)
                {
                    if (all.Contains(substitution))
                        continue;

                    var parsed = EmailAddress.Parse(substitution);
                    copy.Add(parsed);
                    all.Add(parsed.FullAddress);
                }
            }
        }

        return AddressListParser.Format(copy);
    }
}
