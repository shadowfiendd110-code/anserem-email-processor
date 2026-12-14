using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anserem.EmailProcessor.Core.Processing;

/// <summary>
/// Обработчик поля Copy на основе бизнес-правил.
/// </summary>
public interface ICopyFieldProcessor
{
    /// <summary>
    /// Обрабатывает поле Copy на основе To и Copy в соответствии с бизнес-правилами.
    /// </summary>
    /// <param name="toField">Строка поля To.</param>
    /// <param name="copyField">Строка поля Copy.</param>
    /// <returns>Обновлённое и отформатированное значение поля Copy.</returns>
    string Process(string toField, string copyField);
}
