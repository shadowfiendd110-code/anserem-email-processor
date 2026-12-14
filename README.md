# Anserem.EmailProcessor

Тестовое задание для компании Anserem на должность «Разработчик .NET & JS».

Сервис обрабатывает поле **Copy** email-письма по бизнес-правилам:
если в **To** или **Copy** есть адрес с доменом из списка доменов, то в **Copy**
добавляются адреса для подстановки; если присутствует адрес-исключение —
подстановка не выполняется, а уже имеющиеся адреса для подстановки удаляются.
Поле **To** не изменяется.

## Стек

- C# 12, .NET 9 (ASP.NET Core Web API, controllers)
- System.Text.Json
- Swashbuckle.AspNetCore (Swagger UI)
- xUnit + Microsoft.AspNetCore.Mvc.Testing

## Структура решения
```text
Anserem.EmailProcessor/
├── Anserem.EmailProcessor.Core/         # бизнес-логика, без зависимостей от ASP.NET
│   ├── Models/                          # EmailAddress, DomainRule
│   ├── Parsing/                         # AddressListParser
│   ├── Processing/                      # ICopyFieldProcessor, CopyFieldProcessor
│   └── Rules/                           # IRuleProvider, RuleProvider, RuleOptions, RuleOptionsExtensions
├── Anserem.EmailProcessor.Api/          # веб-сервис
│   ├── Controllers/EmailController.cs   # POST /api/email/process
│   ├── Contracts/                       # ProcessEmailRequest, ProcessEmailResponse
│   ├── appsettings.json                 # секция Rules
│   └── Program.cs                       # DI, Swagger, /health
├── Anserem.EmailProcessor.Core.Tests/   # unit-тесты бизнес-логики
├── Anserem.EmailProcessor.Api.Tests/    # интеграционные тесты HTTP
└── Anserem.EmailProcessor.sln
```