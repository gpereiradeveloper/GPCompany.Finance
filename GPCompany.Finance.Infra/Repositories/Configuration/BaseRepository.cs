using GPCompany.Finance.Domain.Entities.Base;
using GPCompany.Finance.Domain.Repositories.Configuration;
using GPCompany.Finance.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Infra.Repositories.Configuration
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : EntityBase
    {
        protected readonly EFContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(EFContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public T Create(T entity)
        {
            _context.Add(entity);
            _context.SaveChanges();

            return entity;
        }

        public IEnumerable<T> CreateMany(IEnumerable<T> entities)
        {
            _context.AddRange(entities);
            _context.SaveChanges();

            return entities;
        }

        public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _context.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<IEnumerable<T>> CreateManyAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            await _context.AddRangeAsync(entities, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entities;
        }

        public T? GetById(Guid id)
        {
            return _dbSet.Find(new object[] { id });
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }
    }
}
