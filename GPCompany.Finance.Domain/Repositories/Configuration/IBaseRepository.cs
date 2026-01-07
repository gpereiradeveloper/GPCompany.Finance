using GPCompany.Finance.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Domain.Repositories.Configuration
{
    public interface IBaseRepository<T>  where T : EntityBase
    {
        T Create(T entity);
        IEnumerable<T> CreateMany(IEnumerable<T> entities);
        Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
        Task<IEnumerable<T>> CreateManyAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        T? GetById(Guid id);
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
