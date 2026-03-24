using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interface
{
    public interface IUnitOfWork
    {
        Task CommitAsync(CancellationToken cancellationToken);
    }
}
