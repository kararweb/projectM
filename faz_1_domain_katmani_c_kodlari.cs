// =======================================================
// Faz 3 – Muhasebe Genişletme ve Türkiye Uyumu
// =======================================================

namespace Accounting.Domain.Extensions
{
    using System;

    // ---------------------------
    // Value Object: Tax
    // ---------------------------
    public sealed record Tax(decimal Rate, string Description)
    {
        public Tax
        {
            if (Rate < 0 || Rate > 100)
                throw new ArgumentException("Tax rate must be between 0 and 100");

            if (string.IsNullOrWhiteSpace(Description))
                throw new ArgumentException("Tax description is required");
        }
    }

    // ---------------------------
    // Extended JournalLine with Tax
    // ---------------------------
    public class JournalLineWithTax : JournalLine
    {
        public Tax Tax { get; }

        public JournalLineWithTax(Guid accountId, Money debit, Money credit, string description, Tax tax)
            : base(accountId, debit, credit, description)
        {
            Tax = tax;
        }
    }

    // ---------------------------
    // Exchange Rate Handling
    // ---------------------------
    public sealed record ExchangeRate(decimal Rate, string FromCurrency, string ToCurrency)
    {
        public ExchangeRate
        {
            if (Rate <= 0)
                throw new ArgumentException("Exchange rate must be positive");

            if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency))
                throw new ArgumentException("Currency codes are required");
        }

        public Money Convert(Money amount)
        {
            if (amount.CurrencyCode != FromCurrency)
                throw new InvalidOperationException("Currency mismatch");

            return new Money(amount.Amount * Rate, ToCurrency);
        }
    }

    // ---------------------------
    // Fiscal Period
    // ---------------------------
    public class FiscalPeriod
    {
        public int Year { get; }
        public int Month { get; }
        public bool IsClosed { get; private set; }

        public FiscalPeriod(int year, int month)
        {
            Year = year;
            Month = month;
            IsClosed = false;
        }

        public void Close() => IsClosed = true;
        public void Reopen() => IsClosed = false;
    }

    // ---------------------------
    // JournalEntry Post with Fiscal Check
    // ---------------------------
    public static class JournalEntryExtensions
    {
        public static void PostWithFiscalCheck(this JournalEntry entry, FiscalPeriod period)
        {
            if (period.IsClosed)
                throw new InvalidOperationException("Cannot post journal entry to a closed fiscal period");

            entry.Post();
        }
    }
}
