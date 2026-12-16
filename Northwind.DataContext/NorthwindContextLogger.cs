using System.Globalization;
using static System.Environment;

namespace Northwind.DataContext;

public abstract class NorthwindContextLogger
{
    public static void WriteLine(string message)
    {
        var folderPath = Path.Combine(GetFolderPath(SpecialFolder.Desktop), "book-logs");
        
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);
        
        var dateTimeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        
        var path = Path.Combine(folderPath, $"{dateTimeStamp}.log");
        
        var textFile = File.AppendText(path);
        textFile.WriteLine(message);
        textFile.Close();
    }
}