using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Anserem.EmailProcessor.Core.Models;

namespace Anserem.EmailProcessor.Core.Rules;

/// <summary>
/// Поставщик доменных правил обработки поля Copy.
/// </summary>
public interface IRuleProvider
{
    /// <summary>
    /// Возвращает список доменных правил.
    /// </summary>
    /// <returns>Список <see cref="DomainRule"/>.</returns>
    IReadOnlyList<DomainRule> GetRules();
}
