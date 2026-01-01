// =======================================================
// Faz 4 – Desktop UI (WPF) + MVVM + Application Layer
// =======================================================

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Accounting.Domain;
using Accounting.Application;

namespace Accounting.UI.ViewModels
{
    // ---------------------------
    // Base ViewModel
    // ---------------------------
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // ---------------------------
    // AccountPlan ViewModel
    // ---------------------------
    public class AccountPlanViewModel : ViewModelBase
    {
        private readonly AccountingDbContext _context;

        public ObservableCollection<Account> Accounts { get; } = new();

        public AccountPlanViewModel(AccountingDbContext context)
        {
            _context = context;
            LoadAccounts();
        }

        private void LoadAccounts()
        {
            Accounts.Clear();
            foreach(var acc in _context.Accounts)
                Accounts.Add(acc);
        }
    }

    // ---------------------------
    // JournalEntry ViewModel
    // ---------------------------
    public class JournalEntryViewModel : ViewModelBase
    {
        private readonly JournalService _journalService;

        public ObservableCollection<JournalLine> Lines { get; } = new();
        public DateTime EntryDate { get; set; } = DateTime.Today;
        public string Description { get; set; }

        public ICommand AddLineCommand { get; }
        public ICommand PostEntryCommand { get; }

        public JournalEntryViewModel(JournalService journalService)
        {
            _journalService = journalService;

            AddLineCommand = new RelayCommand(AddLine);
            PostEntryCommand = new RelayCommand(PostEntry);
        }

        private void AddLine(object parameter)
        {
            // Burada parametre olarak UI'dan AccountId, Debit/Credit, Description alacağız
            // Örnek ekleme
            var line = new JournalLine(Guid.NewGuid(), new Money(100, "TRY"), Money.Zero("TRY"), "Test Line");
            Lines.Add(line);
        }

        private void PostEntry(object parameter)
        {
            _journalService.CreateJournalEntry(Guid.NewGuid(), EntryDate, Description, new System.Collections.Generic.List<JournalLine>(Lines));
        }
    }

    // ---------------------------
    // Simple RelayCommand
    // ---------------------------
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object,bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
