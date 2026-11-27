using System.Text;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services;

public class FileExportService
{
    public void ExportToTxt(string filePath, IEnumerable<KeyLogEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Geçersiz dosya yolu belirtildi.");

        var entryList = entries.ToList();
        if (entryList.Count == 0)
            throw new InvalidOperationException("Kaydedilecek herhangi bir tuş kaydı bulunmuyor.");

        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);
        writer.WriteLine("==========================================================================");
        writer.WriteLine("YMH 219 - EĞİTSEL KEY EVENT LOGGER KAYIT RAPORU");
        writer.WriteLine($"Oluşturulma Tarihi : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"Toplam Olay Sayısı : {entryList.Count}");
        writer.WriteLine("==========================================================================");
        writer.WriteLine();

        foreach (var entry in entryList)
        {
            writer.WriteLine(entry.ToString());
        }
    }
}