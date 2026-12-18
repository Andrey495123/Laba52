using System;
using Model;
using System.Collections.Generic;
using DataAccessLayer;

namespace BusinessLogical
{
    public class Logic : ILogic
    {
        private IRepository<Cat> _repository;
        private ICatAnalytics _analytics;

        public Logic(IRepository<Cat> repository, ICatAnalytics analytics)
        {
            _repository = repository;
            _analytics = analytics;

        }

        public void AddCat(string name, string color, int age)
        {
            Cat cat = new Cat() { Name = name, Color = color, Age = age };
            _repository.Add(cat);
        }

        
        public void RemoveCat(int id)
        {
            _repository.Delete(id);
        }

        
        public void UpdateCat(int id, string name, string color, int age)
        {
            Cat cat = new Cat() { Id = id, Name = name, Color = color, Age = age };
            _repository.Update(cat);
        }

        
        public Cat GetCatById(int id)
        {
            return _repository.ReadById(id);
        }

        
        public List<Cat> GetAllCats()
        {
            return _repository.ReadAll();
        }

        
        public string GetAll()
        {
            string s = string.Empty;
            s += "Id".PadRight(5) + "| " + "Имя".PadRight(15) + "| " + "Окрас".PadRight(15) + "| " + "Возраст".PadRight(8) + "\n";
            s += new string('-', 42) + "\n";

            foreach (Cat cat in GetAllCats())
            {
                s += cat.Id.ToString().PadRight(5) + "| " + cat.Name.PadRight(15) + "| " + cat.Color.PadRight(15) + "| " + cat.Age.ToString().PadRight(8) + "\n";
            }
            return s;
        }
        public double GetAverageAge()
        {
            return _analytics.GetAverageAge();
        }

        public Dictionary<string, List<Cat>> GroupByColor()
        {
            return _analytics.GroupByColor();
        }
    }
}