// =======================================================
// Faz 8 – Gelişmiş Raporlama ve Lisanslama
// =======================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Accounting.Infrastructure;
using Accounting.Domain;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Reporting
{
    // ---------------------------
    // Advanced Report Service
    // ---------------------------
    public class AdvancedReportService
    {
        private readonly AccountingDbContext _context;

        public AdvancedReportService(AccountingDbContext context)
        {
            _context = context;
        }

        // Bilanço / Balance Sheet
        public IEnumerable<(string AccountCode, string AccountName, decimal Debit, decimal Credit, decimal Balance)> GetBalanceSheet(Guid companyId)
        {
            var accounts = _context.Accounts;
            var journalLines = _context.JournalLines;

            var report = from acc in accounts
                         join line in journalLines on acc.Id equals line.AccountId into lines
                         let debit = lines.Sum(l => l.Debit.Amount)
                         let credit = lines.Sum(l => l.Credit.Amount)
                         select (
                             AccountCode: acc.Code,
                             AccountName: acc.Name,
                             Debit: debit,
                             Credit: credit,
                             Balance: debit - credit
                         );
            return report;
        }

        // Gelir Tablosu / Income Statement
        public IEnumerable<(string AccountName, decimal Amount)> GetIncomeStatement(Guid companyId)
        {
            var income = _context.Accounts.Where(a => a.Type == AccountType.Income);
            var expense = _context.Accounts.Where(a => a.Type == AccountType.Expense);

            var report = new List<(string, decimal)>();

            foreach(var acc in income)
            {
                var total = _context.JournalLines.Where(l => l.AccountId == acc.Id).Sum(l => l.Credit.Amount - l.Debit.Amount);
                report.Add((acc.Name, total));
            }

            foreach(var acc in expense)
            {
                var total = _context.JournalLines.Where(l => l.AccountId == acc.Id).Sum(l => l.Debit.Amount - l.Credit.Amount);
                report.Add((acc.Name, total));
            }

            return report;
        }
    }
}

namespace Accounting.Application.Licensing
{
    // ---------------------------
    // Simple License Manager
    // ---------------------------
    public class LicenseManager
    {
        private readonly string _licenseFilePath;

        public LicenseManager(string licenseFilePath)
        {
            _licenseFilePath = licenseFilePath;
        }

        public void CreateLicense(Guid companyId, int userCount, DateTime expiryDate, string secretKey)
        {
            var data = $"{companyId}|{userCount}|{expiryDate:yyyy-MM-dd}";
            var encrypted = Encrypt(data, secretKey);
            File.WriteAllText(_licenseFilePath, encrypted);
        }

        public bool ValidateLicense(string secretKey, out string message)
        {
            message = string.Empty;

            if(!File.Exists(_licenseFilePath))
            {
                message = "License file not found.";
                return false;
            }

            var encrypted = File.ReadAllText(_licenseFilePath);
            var decrypted = Decrypt(encrypted, secretKey);

            var parts = decrypted.Split('|');
            if(parts.Length != 3)
            {
                message = "Invalid license format.";
                return false;
            }

            var expiryDate = DateTime.Parse(parts[2]);
            if(DateTime.Today > expiryDate)
            {
                message = "License expired.";
                return false;
            }

            return true;
        }

        private static string Encrypt(string plainText, string key)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32));
            aes.IV = new byte[16];

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var bytes = Encoding.UTF8.GetBytes(plainText);
            var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(encrypted);
        }

        private static string Decrypt(string cipherText, string key)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32));
            aes.IV = new byte[16];

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var bytes = Convert.FromBase64String(cipherText);
            var decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
