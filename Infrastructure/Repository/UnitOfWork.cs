using System;
using System.Collections.Generic;
using System.Text;
using Application.Interface;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository
{
    public class UnitOfWork(AppDbContext appContext, ILogger<UnitOfWork> logger) : IUnitOfWork
    {
        private readonly ILogger<UnitOfWork> _logger = logger;
        private readonly AppDbContext _appContext = appContext;
        public async Task CommitAsync(CancellationToken ct = default)
        {
            try
            {
                await _appContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "DB update failed");
                throw; // let the handler decide what to return
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("DB commit cancelled");
                throw;
            }
        }
    }
}
