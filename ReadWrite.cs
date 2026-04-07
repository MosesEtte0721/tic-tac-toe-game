namespace ReadWriteFiles;
public class ReadWrite
{
    public static void WriteToFile(string filePath, string text)
    {
        File.WriteAllText(filePath, text);
    }

    public static void ReadFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);
            Console.WriteLine(content);
        }
        else
        {
            Console.WriteLine($"File not found: {filePath}");
        }
        // Console.WriteLine(File.Exists(filePath) ? $"File exists: {filePath}" : $"File does not exist: {filePath}");
    }

    public static void AppendToFile(string filePath, string text)
    {
        File.AppendAllText(filePath, text);
    }
}