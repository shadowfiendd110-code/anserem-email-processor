using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Anserem.EmailProcessor.Core.Models;

namespace Anserem.EmailProcessor.Core.Rules;

/// <summary>
/// Провайдер правил, получающий готовый список извне (из конфигурации Api).
/// Core не зависит от Microsoft.Extensions.Options.
/// </summary>
public sealed class RuleProvider : IRuleProvider
{
    private readonly IReadOnlyList<DomainRule> _rules;

    /// <summary>
    /// Инициализирует провайдер готовым списком правил.
    /// </summary>
    /// <param name="rules">Список доменных правил.</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="rules"/> равен <c>null</c>.</exception>
    public RuleProvider(IReadOnlyList<DomainRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules;
    }

    /// <summary>
    /// Возвращает список доменных правил.
    /// </summary>
    /// <returns>Список <see cref="DomainRule"/>.</returns>
    public IReadOnlyList<DomainRule> GetRules() => _rules;
}
