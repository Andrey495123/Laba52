using DataAccessLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public class CatAnalytics : ICatAnalytics
    {
        private IRepository<Cat> _repository;

        public CatAnalytics(IRepository<Cat> repository)
        {
            _repository = repository;
        }

        public double GetAverageAge()
        {
            var cats = _repository.ReadAll();
            if (cats.Count == 0) return 0;

            double sum = 0;
            foreach (Cat cat in cats) sum += cat.Age;
            return sum / cats.Count;
        }

        public Dictionary<string, List<Cat>> GroupByColor()
        {
            var groups = new Dictionary<string, List<Cat>>();
            foreach (Cat cat in _repository.ReadAll())
            {
                if (!groups.ContainsKey(cat.Color))
                    groups[cat.Color] = new List<Cat>();
                groups[cat.Color].Add(cat);
            }
            return groups;
        }
    }
}
