/*
FileManager handles writing game results to a file and reading previous results back.
Uses System.IO — satisfies the File I/O additional requirement.

Enhancements over original:
  - SaveResult() writes timestamp, result, full move history (via Move struct),
    and the final board snapshot so every game is fully auditable.
  - ShowPreviousResults() shows only the last 10 non-empty lines to keep the
    screen clean during long sessions.
*/
using System.IO;
using System.Collections.Generic;
using MoveNamespace;

namespace FileNamespace;

public class FileManager
{
    // Write result + move history + board snapshot to the log file.
    public void SaveResult(string path, string result,
                           string boardSnapshot = "",
                           List<Move>? moveHistory = null)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var sb = new System.Text.StringBuilder();

        sb.AppendLine($"[{timestamp}] Result: {result}");

        // Write every move from the Move struct list.
        if (moveHistory != null && moveHistory.Count > 0)
        {
            sb.AppendLine("Move History:");
            foreach (Move move in moveHistory)
                sb.AppendLine($"  {move}");   // uses Move.ToString()
        }

        // Write the final board state.
        if (!string.IsNullOrEmpty(boardSnapshot))
        {
            sb.AppendLine("Final Board:");
            sb.AppendLine(boardSnapshot);
        }

        sb.AppendLine(new string('-', 35));
        File.AppendAllText(path, sb.ToString());
    }

    // Display the last 10 non-empty lines from the log.
    public void ShowPreviousResults(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("No previous results found.");
            return;
        }

        string[] allLines = File.ReadAllLines(path);
        var recent = allLines
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .TakeLast(10)
            .ToArray();

        Console.WriteLine("_____ Recent Game Results _____");
        foreach (string line in recent)
            Console.WriteLine(line);
        Console.WriteLine("_______________________________");
    }
}
