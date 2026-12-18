using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    public class EntityRepository : IRepository<Cat>
    {
        private readonly DBContext _context;
        private readonly DbSet<Cat> _dbSet;

        public EntityRepository(DBContext context)
        {
            _context = context;
            _dbSet = context.Set<Cat>();
        }

        public void Add(Cat entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
            }
        }

        public List<Cat> ReadAll()
        {
            return _dbSet.ToList();
        }

        public Cat ReadById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Update(Cat entity)
        {
            var existingCat = _dbSet.Find(entity.Id);

            if (existingCat != null)
            {
                existingCat.Name = entity.Name;
                existingCat.Color = entity.Color;
                existingCat.Age = entity.Age;

                _context.SaveChanges();
            }
        }
    }
}