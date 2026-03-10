using Microsoft.EntityFrameworkCore;
using Syllabus.Core.Interfaces;
using Syllabus.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly SyllabusDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(SyllabusDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public List<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public IQueryable<T> Query()
        {
            return _context.Set<T>();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }
}
