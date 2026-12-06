using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tetris
{
    public class Record
    {
        public string Name { get; set; } = "";
        public int Score { get; set; }
        public string Difficulty { get; set; } = ""; 
    }
    public static class Records
    {
        private const int MaxRecords = 10;
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records.txt");
        public static List<Record> Load()
        {
            var list = new List<Record>();
            if (!File.Exists(FilePath)) return list;
            try
            {
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split(';');

                    if (parts.Length >= 2 && int.TryParse(parts[1], out int score))
                    {
                        list.Add(new Record
                        {
                            Name = parts[0].Trim(),
                            Score = score,
                            Difficulty = parts.Length > 2 ? parts[2].Trim() : "-"
                        });
                    }
                }
            }
            catch {  }
            return list.OrderByDescending(r => r.Score).Take(MaxRecords).ToList();
        }
        public static void Add(List<Record> records, string name, int score, string difficulty)
        {
            if (string.IsNullOrWhiteSpace(name)) name = "Игрок";

            records.Add(new Record { Name = name.Trim(), Score = score, Difficulty = difficulty });

            var top = records.OrderByDescending(r => r.Score).Take(MaxRecords).ToList();
            records.Clear();
            records.AddRange(top);
            Save(records);
        }
        private static void Save(List<Record> records)
        {
            try
            {
                File.WriteAllLines(FilePath, records.Select(r => $"{r.Name};{r.Score};{r.Difficulty}"));
            }
            catch {  }
        }
    }
}