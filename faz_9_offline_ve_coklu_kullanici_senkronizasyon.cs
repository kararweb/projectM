// =======================================================
// Faz 9 – Offline ve Çoklu Kullanıcı Senkronizasyon
// =======================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Accounting.Domain;
using Accounting.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Sync
{
    // ---------------------------
    // Local Cache / Offline Storage
    // ---------------------------
    public class OfflineStorage
    {
        private readonly List<JournalEntry> _localEntries = new();

        public void SaveEntry(JournalEntry entry)
        {
            _localEntries.Add(entry);
        }

        public IEnumerable<JournalEntry> GetPendingEntries() => _localEntries.Where(e => !e.IsPosted);

        public void ClearPostedEntries()
        {
            _localEntries.RemoveAll(e => e.IsPosted);
        }
    }

    // ---------------------------
    // Synchronization Service
    // ---------------------------
    public class SyncService
    {
        private readonly AccountingDbContext _centralDb;
        private readonly OfflineStorage _offlineStorage;

        public SyncService(AccountingDbContext centralDb, OfflineStorage offlineStorage)
        {
            _centralDb = centralDb;
            _offlineStorage = offlineStorage;
        }

        // Senkronizasyon işlemi
        public void SyncPendingEntries(Guid companyId)
        {
            var pending = _offlineStorage.GetPendingEntries().ToList();

            foreach(var entry in pending)
            {
                // Central DB'ye ekle
                var exists = _centralDb.JournalEntries.Any(j => j.Id == entry.Id);
                if(!exists)
                {
                    _centralDb.JournalEntries.Add(entry);
                    entry.Post();
                }
            }

            _centralDb.SaveChanges();
            _offlineStorage.ClearPostedEntries();
        }
    }

    // ---------------------------
    // Multi-User Concurrency Control
    // ---------------------------
    public class ConcurrencyHelper
    {
        public static void CheckAndMergeConflicts(AccountingDbContext centralDb, JournalEntry offlineEntry)
        {
            var centralEntry = centralDb.JournalEntries.Include(j => j.Lines).FirstOrDefault(j => j.Id == offlineEntry.Id);

            if(centralEntry != null)
            {
                // Basit merge: conflict varsa log tut, manuel inceleme gerek
                Console.WriteLine($"Conflict detected for JournalEntry {offlineEntry.Id}");
            }
        }
    }
}
