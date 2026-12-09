using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace calculator
{
    internal sealed class CalculationLog
    {
        public string FilePath { get; }

        public CalculationLog(string filePath)
        {
            FilePath = filePath;
        }

        public void Append(CalculationResult result)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));

            string timestamp = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture);
            string mode = result.AngleMode == AngleMode.Degrees ? "градусы" : "радианы";
            var lines = new List<string> { $"[{timestamp}] {mode} | {result.Expression}" };
            for (int i = 0; i < result.Steps.Count; i++)
                lines.Add($"  {i + 1}. {result.Steps[i]}");

            lines.Add($"  Результат = {CalculationNumber.Format(result.Value)}");
            lines.Add(string.Empty);
            File.AppendAllLines(FilePath, lines, Encoding.UTF8);
        }
    }
}
