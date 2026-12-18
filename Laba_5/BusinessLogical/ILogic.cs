using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс бизнес-логики для управления питомником (CRUD операции).
    /// </summary>
    public interface ILogic
    {
        /// <summary>
        /// Добавляет нового кота в базу данных.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        /// <param name="color">Цвет кота.</param>
        /// <param name="age">Возраст кота.</param>
        void AddCat(string name, string color, int age);

        /// <summary>
        /// Удаляет кота из базы данных по его уникальному ID.
        /// </summary>
        /// <param name="id">Уникальный ID кота.</param>
        void RemoveCat(int id);

        /// <summary>
        /// Обновляет данные существующего кота.
        /// </summary>
        /// <param name="id">Id кота, данные которого нужно изменить.</param>
        /// <param name="name">Новое имя.</param>
        /// <param name="color">Новый цвет.</param>
        /// <param name="age">Новый возраст.</param>
        void UpdateCat(int id, string name, string color, int age);

        /// <summary>
        /// Возвращает объект кота по его ID.
        /// </summary>
        /// <param name="id">Уникальный ID кота</param>
        /// <returns>Объект <see cref="Cat"/> или null, если кот не найден</returns>
        Cat GetCatById(int id);

        /// <summary>
        /// Возвращает список всех котов, находящихся в базе данных.
        /// </summary>
        /// <returns>Коллекция объектов <see cref="Cat"/>.</returns>
        List<Cat> GetAllCats();

        /// <summary>
        /// Формирует и возвращает отформатированную строку с таблицей всех котов.
        /// Используется для вывода в консоль.
        /// </summary>
        /// <returns>Строка, представляющая собой таблицу с котами.</returns>
        string GetAll();

        double GetAverageAge();
        Dictionary<string, List<Cat>> GroupByColor();
    }
}
