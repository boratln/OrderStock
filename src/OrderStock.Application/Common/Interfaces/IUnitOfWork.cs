using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        void ClearTrackedEntities();
    }
}
