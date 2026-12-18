using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace AppModel
{
    public interface IModel
    {
        event EventHandler<List<CatDto>> CatsChanged;

        void AddCat(string name, string color, int age);
        void RemoveCat(int id);
        void UpdateCat(int id, string name, string color, int age);

        CatDto GetCatById(int id);
        List<CatDto> GetAllCats();

        double GetAverageAge();
        Dictionary<string, List<CatDto>> GroupByColor();
    }
}
