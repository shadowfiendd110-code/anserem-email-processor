using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anserem.EmailProcessor.Core.Models;

/// <summary>
/// Правило обработки для конкретного домена: сам домен, список исключений и список адресов для подстановки.
/// Все адреса и домен хранятся в нижнем регистре.
/// </summary>
/// <param name="Domain">Домен правила в нижнем регистре.</param>
/// <param name="Exclusions">Множество адресов-исключений в нижнем регистре.</param>
/// <param name="Substitutions">Список адресов для подстановки в нижнем регистре.</param>
public sealed record DomainRule(
    string Domain,
    IReadOnlySet<string> Exclusions,
    IReadOnlyList<string> Substitutions);
