using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс для аналитики и бизнес-функций питомника.
    /// </summary>
    public interface ICatAnalytics
    {
        /// <summary>
        /// Вычисляет средний возраст всех котов в питомнике.
        /// </summary>
        /// <returns>Средний возраст. Если котов нет - возвращает 0.</returns>
        double GetAverageAge();

        /// <summary>
        /// Группирует всех котов по их окрасу.
        /// </summary>
        /// <returns>Словарь, где ключ - это окрас, а значение - список котов с таким окрасом.</returns>
        Dictionary<string, List<Cat>> GroupByColor();
    }
}
