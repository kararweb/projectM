// =======================================================
// Faz 13 – İleri Analitik ve KPI (Key Performance Indicators)
// =======================================================

using System;
using System.Collections.ObjectModel;
using System.Linq;
using Accounting.Application.Reporting;
using Accounting.Infrastructure;

namespace Accounting.UI.ViewModels
{
    public class AnalyticsViewModel : ViewModelBase
    {
        private readonly AdvancedReportService _reportService;

        public ObservableCollection<KPI> KPIs { get; } = new();
        public ObservableCollection<RevenueExpenseTrendPoint> TrendPoints { get; } = new();

        public AnalyticsViewModel(AdvancedReportService reportService)
        {
            _reportService = reportService;
            LoadAnalytics();
        }

        private void LoadAnalytics()
        {
            LoadKPIs();
            LoadTrendPoints();
        }

        private void LoadKPIs()
        {
            KPIs.Clear();
            var balanceSheet = _reportService.GetBalanceSheet(Guid.Empty);

            var totalAssets = balanceSheet.Sum(a => a.Balance > 0 ? a.Balance : 0);
            var totalLiabilities = balanceSheet.Sum(a => a.Balance < 0 ? Math.Abs(a.Balance) : 0);

            KPIs.Add(new KPI { Name = "Total Assets", Value = totalAssets });
            KPIs.Add(new KPI { Name = "Total Liabilities", Value = totalLiabilities });
            KPIs.Add(new KPI { Name = "Equity", Value = totalAssets - totalLiabilities });
        }

        private void LoadTrendPoints()
        {
            TrendPoints.Clear();
            var incomeStatement = _reportService.GetIncomeStatement(Guid.Empty);

            foreach(var item in incomeStatement)
            {
                TrendPoints.Add(new RevenueExpenseTrendPoint
                {
                    Name = item.AccountName,
                    Amount = item.Amount
                });
            }
        }
    }

    public class KPI
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    public class RevenueExpenseTrendPoint
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
}
