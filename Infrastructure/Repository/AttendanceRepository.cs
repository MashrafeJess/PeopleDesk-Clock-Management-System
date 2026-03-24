using System.Linq;
using Application.Interface;
using Domain.Model;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class AttendanceRepository(AppDbContext context) : IAttendanceRepository
    {
        private readonly AppDbContext _context = context;
        public async Task Create(Attendance attendance, CancellationToken cancellationToken)
        {
            await _context.AddAsync(attendance, cancellationToken);
        }

        public async Task<List<Attendance>> GetAllAttendances()
        {
            return await _context.Attendance.ToListAsync();
        }

        public async Task<Attendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await _context.Attendance.FindAsync([id], cancellationToken);
            return entity;
        }

        public async Task UpdateAsync(Attendance attendance, CancellationToken cancellationToken)
        {
            _context.Update(attendance);
        }
        public async Task<Attendance?> GetActiveAttendanceByEmployeeId(Guid employeeId, CancellationToken cancellationToken)
        {
            return await _context.Attendance.FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.ClockOut == null, cancellationToken);
        }
        public async Task<List<Attendance>> GetAttendancesByEmployeeId(Guid employeeId, CancellationToken cancellationToken)
        {
            return await _context.Attendance.Where(a => a.EmployeeId == employeeId).ToListAsync(cancellationToken);
        }
    }
}
