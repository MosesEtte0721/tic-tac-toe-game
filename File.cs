/*
"""
This class handles saving game results to a file and displaying previous results. 
It uses the System.IO namespace for file operations.

"""
*/
namespace FileNamespace;
public class FileManager
    {
        
        public void SaveResult(string path, string result)
        {
            File.AppendAllText(path, $"Result: {result}\n");
        }

        public void ShowPreviousResults(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("No previous results found.");
                return;
            }

            Console.WriteLine("_____Previous Game Results_____");
            foreach (string line in File.ReadLines(path))
            {
                Console.WriteLine(line);
            }
            Console.WriteLine("_______________________________");
        }
    }
