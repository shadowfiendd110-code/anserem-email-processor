using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anserem.EmailProcessor.Core.Rules;

/// <summary>
/// DTO для привязки секции "Rules" из appsettings.json.
/// </summary>
public sealed class RuleOptions
{
    /// <summary>
    /// Список конфигураций доменных правил.
    /// </summary>
    public List<DomainRuleConfig> Domains { get; set; } = new();
}

/// <summary>
/// Конфигурация правила для одного домена.
/// </summary>
public sealed class DomainRuleConfig
{
    /// <summary>
    /// Домен правила.
    /// </summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>
    /// Адреса-исключения для домена.
    /// </summary>
    public List<string> Exclusions { get; set; } = new();

    /// <summary>
    /// Адреса для подстановки в поле Copy.
    /// </summary>
    public List<string> Substitutions { get; set; } = new();
}
