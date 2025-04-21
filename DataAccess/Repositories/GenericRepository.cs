using System.Linq.Expressions;
using DataAccess.Abstract;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class GenericRepository<T>(OnlineEduContext _context) : IRepository<T> where T : class
{
    public DbSet<T> Table{ get => _context.Set<T>();  }
    
    public List<T> GetList()
    {
        return Table.ToList();
    }

    public T GetByFilter(Expression<Func<T, bool>> predicate)
    {
        return Table.Where(predicate).FirstOrDefault();
    }

    public T GetById(int id)
    {
        return Table.Find(id);
    }

    public void Crate(T entity)
    {
        Table.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        Table.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = Table.Find(id);
        Table.Remove(entity);
        _context.SaveChanges();
    }

    public int Count()
    {
        return Table.Count();
    }

    public int FilteredCount(Expression<Func<T, bool>> predicate)
    {
        return Table.Where(predicate).Count();
    }

    public List<T> GetFilteredList(Expression<Func<T, bool>> predicate)
    {
        return Table.Where(predicate).ToList();
    }
}