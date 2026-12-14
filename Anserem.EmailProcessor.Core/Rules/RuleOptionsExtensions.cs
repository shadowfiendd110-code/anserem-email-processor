using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Anserem.EmailProcessor.Core.Models;

namespace Anserem.EmailProcessor.Core.Rules;

/// <summary>
/// Расширения для преобразования <see cref="RuleOptions"/> в доменные правила.
/// </summary>
public static class RuleOptionsExtensions
{
    /// <summary>
    /// Преобразует конфигурацию в список доменных правил с нормализацией регистра
    /// и отбрасыванием пустых значений.
    /// </summary>
    /// <param name="options">Конфигурация правил.</param>
    /// <returns>Список <see cref="DomainRule"/>.</returns>
    /// <exception cref="ArgumentNullException">Если <paramref name="options"/> равен <c>null</c>.</exception>
    public static IReadOnlyList<DomainRule> ToDomainRules(this RuleOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return options.Domains
            .Select(d => new DomainRule(
                Domain: d.Domain.Trim().ToLowerInvariant(),
                Exclusions: d.Exclusions
                    .Select(e => e.Trim().ToLowerInvariant())
                    .Where(e => e.Length > 0)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase),
                Substitutions: d.Substitutions
                    .Select(s => s.Trim().ToLowerInvariant())
                    .Where(s => s.Length > 0)
                    .ToList()))
            .ToList();
    }
}
