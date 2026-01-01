// =======================================================
// Faz 11 – Dashboard ve Gerçek Zamanlı Analitik
// =======================================================

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Accounting.Application.Reporting;
using Accounting.Infrastructure;

namespace Accounting.UI.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly AdvancedReportService _reportService;

        public ObservableCollection<AccountSummary> TopAccounts { get; } = new();
        public ObservableCollection<RevenueExpenseSummary> RevenueExpenseTrend { get; } = new();

        public DashboardViewModel(AdvancedReportService reportService)
        {
            _reportService = reportService;
            LoadDashboard();
        }

        public void LoadDashboard()
        {
            LoadTopAccounts();
            LoadRevenueExpenseTrend();
        }

        private void LoadTopAccounts()
        {
            TopAccounts.Clear();
            var report = _reportService.GetBalanceSheet(Guid.Empty); // tüm şirketler veya seçilen şirket

            foreach(var acc in report.OrderByDescending(r => Math.Abs(r.Balance)).Take(10))
            {
                TopAccounts.Add(new AccountSummary
                {
                    AccountCode = acc.AccountCode,
                    AccountName = acc.AccountName,
                    Balance = acc.Balance
                });
            }
        }

        private void LoadRevenueExpenseTrend()
        {
            RevenueExpenseTrend.Clear();
            var report = _reportService.GetIncomeStatement(Guid.Empty);

            foreach(var item in report)
            {
                RevenueExpenseTrend.Add(new RevenueExpenseSummary
                {
                    AccountName = item.AccountName,
                    Amount = item.Amount
                });
            }
        }
    }

    public class AccountSummary
    {
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public decimal Balance { get; set; }
    }

    public class RevenueExpenseSummary
    {
        public string AccountName { get; set; }
        public decimal Amount { get; set; }
    }
}
