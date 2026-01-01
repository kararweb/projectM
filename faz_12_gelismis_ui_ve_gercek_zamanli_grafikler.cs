// =======================================================
// Faz 12 – Gelişmiş UI, Temalar ve Gerçek Zamanlı Grafikler
// =======================================================

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Accounting.Application.Reporting;
using Accounting.Infrastructure;
using System.Windows.Media;

namespace Accounting.UI.ViewModels
{
    public class AdvancedDashboardViewModel : ViewModelBase
    {
        private readonly AdvancedReportService _reportService;

        public ObservableCollection<AccountSummary> TopAccounts { get; } = new();
        public ObservableCollection<RevenueExpenseSummary> RevenueExpenseTrend { get; } = new();
        public ObservableCollection<ChartPoint> BalanceChartPoints { get; } = new();

        public string Theme { get; private set; } = "Light";

        public AdvancedDashboardViewModel(AdvancedReportService reportService)
        {
            _reportService = reportService;
            LoadDashboard();
        }

        public void LoadDashboard()
        {
            LoadTopAccounts();
            LoadRevenueExpenseTrend();
            LoadBalanceChart();
        }

        public void SwitchTheme(string theme)
        {
            Theme = theme;
            OnPropertyChanged(nameof(Theme));
        }

        private void LoadTopAccounts()
        {
            TopAccounts.Clear();
            var report = _reportService.GetBalanceSheet(Guid.Empty);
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

        private void LoadBalanceChart()
        {
            BalanceChartPoints.Clear();
            var report = _reportService.GetBalanceSheet(Guid.Empty);
            foreach(var acc in report.Take(10))
            {
                BalanceChartPoints.Add(new ChartPoint
                {
                    Label = acc.AccountName,
                    Value = acc.Balance,
                    Color = acc.Balance >= 0 ? Colors.Green : Colors.Red
                });
            }
        }
    }

    public class ChartPoint
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public Color Color { get; set; }
    }
}
