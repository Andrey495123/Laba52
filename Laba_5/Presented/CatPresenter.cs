using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using AppModel;

namespace Presenter
{
    public class CatPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        public CatPresenter(IView view, IModel model)
        {
            _view = view;
            _model = model;

            _view.AddCatRequested += AddCat;
            _view.ShowCatsRequested += ShowCats;
            _view.DeleteCatRequested += DeleteCat;
            _view.UpdateCatRequested += UpdateCat;
            _view.AverageAgeRequested += ShowAverageAge;
            _view.OpenGroupsRequested += OpenGroupsWindow;

            _model.CatsChanged += Model_CatsChanged;
        }

        private void AddCat(object sender, EventArgs e)
        {
            string name = _view.CatName;
            string color = _view.CatColor;

            int age;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(color))
            {
                _view.ShowMessage("Заполни все поля!");
                return;
            }

            if (name.Length > 15 || color.Length > 15)
            {
                _view.ShowMessage(
                    "Имя и окрас не должны превышать 15 символов!");
                return;
            }

            if (!int.TryParse(_view.CatAge, out age) ||
                age < 0 || age > 40)
            {
                _view.ShowMessage(
                    "Возраст должен быть от 0 до 40!");
                return;
            }

            _model.AddCat(name, color, age);
            _view.ShowMessage("Кот добавлен!");
            _view.ClearInputs();
        }

        private void ShowCats(object sender, EventArgs e)
        {
            _view.DisplayCats(_model.GetAllCats());
        }

        private void DeleteCat(object sender, EventArgs e)
        {
            int id = _view.SelectedCatId;

            if (_model.GetCatById(id) == null)
            {
                _view.ShowMessage("Кот не найден!");
                return;
            }

            _model.RemoveCat(id);
            _view.ShowMessage("Кот удален!");
        }

        private void UpdateCat(object sender, EventArgs e)
        {
            int id = _view.SelectedCatId;
            var cat = _model.GetCatById(id);

            if (cat == null)
            {
                _view.ShowMessage("Кот не найден!");
                return;
            }

            string name = string.IsNullOrWhiteSpace(_view.CatName)
                ? cat.Name : _view.CatName;

            string color = string.IsNullOrWhiteSpace(_view.CatColor)
                ? cat.Color : _view.CatColor;

            int age = cat.Age;

            if (!string.IsNullOrWhiteSpace(_view.CatAge))
            {
                if (!int.TryParse(_view.CatAge, out age) ||
                    age < 0 || age > 40)
                {
                    _view.ShowMessage(
                        "Возраст должен быть от 0 до 40!");
                    return;
                }
            }

            if (name.Length > 15 || color.Length > 15)
            {
                _view.ShowMessage(
                    "Имя и окрас не должны превышать 15 символов!");
                return;
            }

            _model.UpdateCat(id, name, color, age);
            _view.ShowMessage("Данные обновлены!");
            _view.ClearInputs();
        }

        private void ShowAverageAge(object sender, EventArgs e)
        {
            double average = _model.GetAverageAge();
            _view.ShowAverageAge(average);
        }


        private void OpenGroupsWindow(object sender, EventArgs e)
        {
            var groups = _model.GroupByColor();
            _view.ShowGroupsWindow(groups);
        }

        private void Model_CatsChanged(object sender, List<CatDto> cats)
        {
            _view.DisplayCats(cats);
        }
    }
}
