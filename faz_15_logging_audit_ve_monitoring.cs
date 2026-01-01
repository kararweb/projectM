// =======================================================
// Faz 15 – Logging, Audit ve Monitoring
// =======================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Accounting.Infrastructure;
using Accounting.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Monitoring
{
    // ---------------------------
    // Logging Service
    // ---------------------------
    public class AppLogger
    {
        private readonly ILogger<AppLogger> _logger;

        public AppLogger(ILogger<AppLogger> logger)
        {
            _logger = logger;
        }

        public void Info(string message) => _logger.LogInformation(message);
        public void Warning(string message) => _logger.LogWarning(message);
        public void Error(string message, Exception ex = null) => _logger.LogError(ex, message);
    }

    // ---------------------------
    // Audit Service
    // ---------------------------
    public class AuditService
    {
        private readonly AccountingDbContext _context;

        public AuditService(AccountingDbContext context)
        {
            _context = context;
        }

        public void LogAction(Guid userId, string action, string details)
        {
            var audit = new AuditLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(audit);
            _context.SaveChanges();
        }

        public IEnumerable<AuditLog> GetAuditLogs(Guid? userId = null)
        {
            var query = _context.AuditLogs.AsQueryable();
            if(userId.HasValue) query = query.Where(a => a.UserId == userId.Value);
            return query.OrderByDescending(a => a.Timestamp).ToList();
        }
    }

    // ---------------------------
    // Monitoring Service
    // ---------------------------
    public class MonitoringService
    {
        private readonly AccountingDbContext _context;

        public MonitoringService(AccountingDbContext context)
        {
            _context = context;
        }

        public int GetActiveUsers() => _context.UserSessions.Count(s => s.IsActive);

        public int GetPendingJournalEntries() => _context.JournalEntries.Count(j => !j.IsPosted);

        public void HealthCheck()
        {
            Console.WriteLine($"Active Users: {GetActiveUsers()}");
            Console.WriteLine($"Pending Journal Entries: {GetPendingJournalEntries()}");
            Console.WriteLine($"Database Connection: {(_context.Database.CanConnect() ? "OK" : "Failed")}");
        }
    }

    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
