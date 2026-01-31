using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Models.Base;
using MuzoCRM.Infrastructure;

namespace MuzoCRM.Infrastructure.Repositories.Base;

public abstract class RepositoryBase<TEntity> where TEntity : class
{
    protected  readonly DataContext _context;
    protected IQueryable<T> Set<T>() where T : class => _context.Set<T>().AsNoTracking();

    protected RepositoryBase(DataContext context)
    {
        _context = context;
    }

    public virtual ValueTask<TEntity?> GetById(int id, CancellationToken cancellationToken)
    {
        return _context.Set<TEntity>().FindAsync([id], cancellationToken);
    }

    public virtual void Add(TEntity entity)
    {
        _context.Add(entity);
    }

    public virtual void Update(TEntity entity)
    {
        _context.Update(entity);
    }

    public virtual void Delete(TEntity entity)
    {
        if (entity is BaseModel baseEntity)
        {
            baseEntity.DeletedAt = DateTime.Now;

            _context.Attach(entity);

            _context.Entry(entity)
                .Property(nameof(BaseModel.DeletedAt))
                .IsModified = true;
        }
        else
        {
            _context.Remove(entity);
        }
    }
}