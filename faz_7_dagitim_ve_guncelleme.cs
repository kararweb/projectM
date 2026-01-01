// =======================================================
// Faz 7 – Dağıtım, Installer ve Otomatik Güncelleme
// =======================================================

using System;
using System.IO;
using System.Net;
using System.Reflection;
using Accounting.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Deployment
{
    // ---------------------------
    // Database Migration Helper
    // ---------------------------
    public static class DbMigrationHelper
    {
        public static void ApplyMigrations(AccountingDbContext context)
        {
            context.Database.Migrate(); // EF Core migration uygular
        }

        public static void BackupDatabase(string backupFolder)
        {
            if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);
            var backupFile = Path.Combine(backupFolder, $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

            // PostgreSQL için örnek: pg_dump kullanımı
            var connectionString = context.Database.GetConnectionString();
            var command = $"pg_dump {connectionString} -f {backupFile}";
            // Dış proses ile çalıştır
            System.Diagnostics.Process.Start("cmd.exe", $"/C {command}");
        }
    }

    // ---------------------------
    // Auto Update Helper
    // ---------------------------
    public static class AutoUpdater
    {
        public static void CheckAndUpdate(string updateUrl, string localPath)
        {
            using (var client = new WebClient())
            {
                var remoteVersion = client.DownloadString(updateUrl + "/version.txt").Trim();
                var localVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();

                if (remoteVersion != localVersion)
                {
                    var updateFile = Path.Combine(localPath, "update.zip");
                    client.DownloadFile(updateUrl + "/update.zip", updateFile);

                    // Zip açma ve uygulama güncelleme
                    System.IO.Compression.ZipFile.ExtractToDirectory(updateFile, localPath, true);

                    // Restart uygulama
                    System.Diagnostics.Process.Start(Path.Combine(localPath, "AccountingApp.exe"));
                    Environment.Exit(0);
                }
            }
        }
    }

    // ---------------------------
    // Installer / Setup Notları
    // ---------------------------
    /*
        1. ClickOnce veya MSI Setup projesi kullanabilirsiniz.
        2. Kurulum sırasında:
           - .NET 6 / 7 runtime kontrolü
           - PostgreSQL client / driver yükleme
           - İlk kullanıcı ve firma kayıt ekranı
        3. Installer sonrası AutoUpdater ile periyodik güncelleme kontrolü
        4. Backup işlemleri otomatik olarak günlük yapılabilir
    */
}
