using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет нового кота в базу данных.
        /// </summary>
        /// <param name="entity">Объект кота, который нужно добавить.</param>
        void Add(T entity);
        /// <summary>
        /// Удаляет кота из базы данных по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Уникальный Id кота, которого нужно удалить.</param>
        void Delete(int id);
        /// <summary>
        /// Возвращает список всех котов, находящихся в базе данных.
        /// </summary>
        /// <returns>Коллекция объектов <see cref="Cat"/>.</returns>
        List<T> ReadAll();
        /// <summary>
        /// Находит и возвращает кота по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор кота.</param>
        /// <returns>Объект <see cref="Cat"/> или null, если кот с таким Id не найден.</returns>
        T ReadById(int id);
        /// <summary>
        /// Обновляет данные существующего кота в базе данных.
        /// </summary>
        /// <param name="entity">Объект кота с обновленными данными.</param>
        void Update(T entity);
    }
}
