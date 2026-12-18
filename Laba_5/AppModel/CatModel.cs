using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogical;
using Model;
using Shared;

namespace AppModel
{
    /// <summary>
    /// Модель приложения, отвечающая за работу с данными о котах.
    /// </summary>
    public class CatModel : IModel
    {
        private readonly ILogic _logic;

        /// <summary>
        /// Событие, возникающее при изменении данных о котах.
        /// </summary>
        public event EventHandler<List<CatDto>> CatsChanged;

        /// <summary>
        /// Создаёт модель и получает бизнес-логику.
        /// </summary>
        /// <param name="logic">Объект бизнес-логики.</param>
        public CatModel(ILogic logic)
        {
            _logic = logic;
        }

        /// <summary>
        /// Преобразует доменный объект Cat в объект передачи данных CatDto.
        /// </summary>
        /// <param name="cat">Доменный объект кота.</param>
        /// <returns>Объект CatDto или null.</returns>
        private CatDto ConvertToDto(Cat cat)
        {
            if (cat == null)
                return null;

            return new CatDto
            {
                Id = cat.Id,
                Name = cat.Name,
                Color = cat.Color,
                Age = cat.Age
            };
        }

        /// <summary>
        /// Добавляет нового кота.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        /// <param name="color">Окрас кота.</param>
        /// <param name="age">Возраст кота.</param>
        public void AddCat(string name, string color, int age)
        {
            _logic.AddCat(name, color, age);
            OnCatsChanged();
        }

        /// <summary>
        /// Удаляет кота по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор кота.</param>
        public void RemoveCat(int id)
        {
            _logic.RemoveCat(id);
            OnCatsChanged();
        }

        /// <summary>
        /// Изменяет информацию о коте.
        /// </summary>
        /// <param name="id">Идентификатор кота.</param>
        /// <param name="name">Новое имя.</param>
        /// <param name="color">Новый окрас.</param>
        /// <param name="age">Новый возраст.</param>
        public void UpdateCat(int id, string name, string color, int age)
        {
            _logic.UpdateCat(id, name, color, age);
            OnCatsChanged();
        }

        /// <summary>
        /// Получает кота по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор кота.</param>
        /// <returns>Данные кота в формате CatDto.</returns>
        public CatDto GetCatById(int id)
        {
            return ConvertToDto(_logic.GetCatById(id));
        }

        /// <summary>
        /// Получает список всех котов.
        /// </summary>
        /// <returns>Список котов в формате CatDto.</returns>
        public List<CatDto> GetAllCats()
        {
            List<CatDto> result = new List<CatDto>();

            foreach (Cat cat in _logic.GetAllCats())
            {
                result.Add(ConvertToDto(cat));
            }

            return result;
        }

        /// <summary>
        /// Группирует котов по окрасу.
        /// </summary>
        /// <returns>Словарь с группами котов.</returns>
        public Dictionary<string, List<CatDto>> GroupByColor()
        {
            Dictionary<string, List<CatDto>> result =
                new Dictionary<string, List<CatDto>>();

            var groups = _logic.GroupByColor();

            foreach (var group in groups)
            {
                List<CatDto> cats = new List<CatDto>();

                foreach (Cat cat in group.Value)
                {
                    cats.Add(ConvertToDto(cat));
                }

                result.Add(group.Key, cats);
            }

            return result;
        }

        /// <summary>
        /// Вычисляет средний возраст всех котов.
        /// </summary>
        /// <returns>Средний возраст котов.</returns>
        public double GetAverageAge()
        {
            return _logic.GetAverageAge();
        }

        /// <summary>
        /// Вызывает событие изменения данных о котах.
        /// </summary>
        protected virtual void OnCatsChanged()
        {
            CatsChanged?.Invoke(this, GetAllCats());
        }
    }
}
