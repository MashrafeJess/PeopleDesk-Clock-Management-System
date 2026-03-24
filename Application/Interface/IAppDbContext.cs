using System;
using System.Collections.Generic;
using System.Text;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Application.Interface
{
    public interface IAppDbContext
    {
        DbSet<Attendance> Attendances { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
