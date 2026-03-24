using System;
using System.Collections.Generic;
using System.Text;
using Domain.Model;

namespace Application.Interface
{
    public interface IAttendanceRepository
    {
        Task<List<Attendance>> GetAllAttendances();
        Task<Attendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task UpdateAsync (Attendance attendance, CancellationToken cancellationToken);
        Task Create(Attendance attendance, CancellationToken cancellationToken);
        Task<Attendance?> GetActiveAttendanceByEmployeeId(Guid employeeId, CancellationToken cancellationToken);
        Task<List<Attendance>> GetAttendancesByEmployeeId(Guid employeeId, CancellationToken cancellationToken);
    }
}
