using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IView
    {
        /// <summary>Событие запроса на добавление кота.</summary>
        event EventHandler AddCatRequested;

        /// <summary>Событие запроса на отображение всех котов.</summary>
        event EventHandler ShowCatsRequested;

        /// <summary>Событие запроса на удаление кота.</summary>
        event EventHandler DeleteCatRequested;

        /// <summary>Событие запроса на изменение данных кота.</summary>
        event EventHandler UpdateCatRequested;

        /// <summary>Событие запроса на получение среднего возраста котов.</summary>
        event EventHandler AverageAgeRequested;

        /// <summary>Событие запроса на группировку котов по окрасу.</summary>
        event EventHandler OpenGroupsRequested;

        /// <summary>Возвращает имя кота.</summary>
        string CatName { get; }

        /// <summary>Возвращает окрас кота.</summary>
        string CatColor { get; }

        /// <summary>Возвращает возраст кота в виде строки.</summary>
        string CatAge { get; }

        /// <summary>Возвращает идентификатор выбранного кота.</summary>
        int SelectedCatId { get; }

        /// <summary>Отображает список котов.</summary>
        /// <param name="cats">Список котов для отображения.</param>
        void DisplayCats(List<CatDto> cats);

        /// <summary>Выводит сообщение пользователю.</summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);

        /// <summary>Отображает средний возраст котов.</summary>
        /// <param name="age">Средний возраст.</param>
        void ShowAverageAge(double age);

        /// <summary>Отображает котов, сгруппированных по окрасу.</summary>
        /// <param name="groups">Группы котов.</param>
        void ShowGroupsWindow(Dictionary<string, List<CatDto>> groups);

        /// <summary>Очищает поля ввода.</summary>
        void ClearInputs();
    }
}
