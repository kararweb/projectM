// =======================================================
// Faz 5 – Güvenlik & Yetkilendirme
// Faz 6 – Raporlama
// =======================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Accounting.Domain;
using Accounting.Infrastructure;

namespace Accounting.Application.Security
{
    // ---------------------------
    // Role & Permission
    // ---------------------------
    public class Role
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; set; }
        public List<string> Permissions { get; } = new();
    }

    public class User
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public List<Role> Roles { get; } = new();

        public bool HasPermission(string permission) => Roles.Any(r => r.Permissions.Contains(permission));
    }

    // ---------------------------
    // UserService
    // ---------------------------
    public class UserService
    {
        private readonly List<User> _users = new();

        public void CreateUser(string username, string passwordHash, Role role)
        {
            var user = new User { Username = username, PasswordHash = passwordHash };
            user.Roles.Add(role);
            _users.Add(user);
        }

        public User Authenticate(string username, string passwordHash)
        {
            return _users.FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        }
    }
}

namespace Accounting.Application.Reporting
{
    using Accounting.Infrastructure;
    using Accounting.Domain;

    // ---------------------------
    // Report Service
    // ---------------------------
    public class ReportService
    {
        private readonly AccountingDbContext _context;

        public ReportService(AccountingDbContext context)
        {
            _context = context;
        }

        // Basit Mizan
        public IEnumerable<(string AccountCode, string AccountName, decimal Debit, decimal Credit)> GetTrialBalance(Guid companyId)
        {
            var accounts = _context.Accounts;
            var journalLines = _context.JournalLines;

            var report = from acc in accounts
                         join line in journalLines on acc.Id equals line.AccountId into lines
                         select (
                             AccountCode: acc.Code,
                             AccountName: acc.Name,
                             Debit: lines.Sum(l => l.Debit.Amount),
                             Credit: lines.Sum(l => l.Credit.Amount)
                         );
            return report;
        }
    }
}
