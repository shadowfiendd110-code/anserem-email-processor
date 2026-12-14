using Anserem.EmailProcessor.Core.Models;
using Anserem.EmailProcessor.Core.Parsing;
using Anserem.EmailProcessor.Core.Processing;
using Anserem.EmailProcessor.Core.Rules;
using Xunit;

namespace Anserem.EmailProcessor.Core.Tests;

/// <summary>
/// Unit-тесты бизнес-логики обработки поля Copy.
/// </summary>
public sealed class CopyFieldProcessorTests
{
    private static ICopyFieldProcessor CreateProcessor()
    {
        var rules = new List<DomainRule>
        {
            new(
                Domain: "tbank.ru",
                Exclusions: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "i.ivanov@tbank.ru" },
                Substitutions: new List<string> { "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" }),
            new(
                Domain: "alfa.com",
                Exclusions: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "s.sergeev@alfa.com", "a.andreev@alfa.com" },
                Substitutions: new List<string> { "v.vladislavovich@alfa.com" }),
            new(
                Domain: "vtb.ru",
                Exclusions: new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                Substitutions: new List<string> { "a.aleksandrov@vtb.ru" })
        };

        return new CopyFieldProcessor(new RuleProvider(rules));
    }

    /// <summary>
    /// Пример 1 из задания: домен alfa.com без исключений — добавляется адрес для подстановки.
    /// </summary>
    [Fact]
    public void Process_AddsSubstitution_WhenDomainPresentWithoutExclusion()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            "f.patit@buisness.com");

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com", result);
    }

    /// <summary>
    /// Пример 2 из задания: есть исключение — подстановка не выполняется.
    /// </summary>
    [Fact]
    public void Process_DoesNotAddSubstitution_WhenExclusionPresent()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "t.kogni@acl.com",
            "i.ivanov@tbank.ru");

        Assert.Equal("i.ivanov@tbank.ru", result);
    }

    /// <summary>
    /// Пример 3 из задания: есть исключение — адреса для подстановки удаляются из Copy.
    /// </summary>
    [Fact]
    public void Process_RemovesSubstitutions_WhenExclusionPresent()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "t.kogni@acl.com; i.ivanov@tbank.ru",
            "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru");

        Assert.Equal("e.gras@tbank.ru", result);
    }

    /// <summary>
    /// Пример 4 из задания: доменов из списка нет — Copy не меняется.
    /// </summary>
    [Fact]
    public void Process_DoesNotChangeCopy_WhenNoDomainMatches()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "z.xcy@email.com",
            "p.rivet@email.com");

        Assert.Equal("p.rivet@email.com", result);
    }

    /// <summary>
    /// Проверяет, что адрес для подстановки не дублируется, если уже есть в Copy.
    /// </summary>
    [Fact]
    public void Process_DoesNotDuplicate_WhenSubstitutionAlreadyInCopy()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "w.petrov@alfa.com",
            "v.vladislavovich@alfa.com");

        Assert.Equal("v.vladislavovich@alfa.com", result);
    }

    /// <summary>
    /// Проверяет, что адрес для подстановки не добавляется, если уже есть в To.
    /// </summary>
    [Fact]
    public void Process_DoesNotAdd_WhenSubstitutionAlreadyInTo()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "w.petrov@alfa.com; v.vladislavovich@alfa.com",
            "");

        Assert.Equal("", result);
    }

    /// <summary>
    /// Проверяет, что при пустых полях возвращается пустая строка.
    /// </summary>
    [Fact]
    public void Process_ReturnsEmpty_WhenBothFieldsEmpty()
    {
        var processor = CreateProcessor();

        var result = processor.Process("", "");

        Assert.Equal("", result);
    }

    /// <summary>
    /// Проверяет регистронезависимость обработки адресов.
    /// </summary>
    [Fact]
    public void Process_IsCaseInsensitive()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "W.Petrov@ALFA.COM",
            "F.Patit@Buisness.com");

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com", result);
    }

    /// <summary>
    /// Проверяет, что для домена без исключений (vtb.ru) добавляется адрес для подстановки.
    /// </summary>
    [Fact]
    public void Process_AddsSubstitution_ForVtbDomain()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            "user@vtb.ru",
            "other@mail.com");

        Assert.Equal("other@mail.com; a.aleksandrov@vtb.ru", result);
    }
}