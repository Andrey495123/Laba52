using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppModel;
using Shared;

namespace Presented
{
    public class CatViewModel : BaseViewModel
    {
        private readonly IModel _model;

        public BindingList<CatDto> Cats { get; private set; }

        // Сигнал о том, что ViewModel подготовлена.
        public event Action<CatViewModel> Ready;

        public CatViewModel(IModel model)
        {
            _model = model;
            Cats = new BindingList<CatDto>();
        }

        /// <summary>
        /// Подготавливает ViewModel и сообщает о готовности.
        /// </summary>
        public void Initialize()
        {
            LoadCats();

            _model.CatsChanged += Model_CatsChanged;

            Ready?.Invoke(this);
        }

        /// <summary>
        /// Загружает список котов из модели.
        /// </summary>
        public void LoadCats()
        {
            UpdateCats(_model.GetAllCats());
        }

        /// <summary>
        /// Обновляет список котов.
        /// </summary>
        private void UpdateCats(List<CatDto> cats)
        {
            Cats.Clear();

            foreach (CatDto cat in cats)
            {
                Cats.Add(cat);
            }
        }

        /// <summary>
        /// Обрабатывает изменение данных в модели.
        /// </summary>
        private void Model_CatsChanged(object sender, List<CatDto> cats)
        {
            UpdateCats(cats);
        }

        /// <summary>
        /// Добавляет кота.
        /// </summary>
        public void AddCat(string name, string color, int age)
        {
            _model.AddCat(name, color, age);
        }

        /// <summary>
        /// Удаляет кота.
        /// </summary>
        public void RemoveCat(int id)
        {
            _model.RemoveCat(id);
        }

        /// <summary>
        /// Изменяет данные кота.
        /// </summary>
        public void UpdateCat(
            int id, string name, string color, int age)
        {
            _model.UpdateCat(id, name, color, age);
        }

        /// <summary>
        /// Получает кота по идентификатору.
        /// </summary>
        public CatDto GetCatById(int id)
        {
            return _model.GetCatById(id);
        }

        /// <summary>
        /// Получает средний возраст котов.
        /// </summary>
        public double GetAverageAge()
        {
            return _model.GetAverageAge();
        }

        /// <summary>
        /// Группирует котов по окрасу.
        /// </summary>
        public Dictionary<string, List<CatDto>> GroupByColor()
        {
            return _model.GroupByColor();
        }
    }
}
