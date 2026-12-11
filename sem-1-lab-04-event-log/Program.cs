using System;
using System.IO;
using System.Collections.Generic;

namespace sem_1_lab_04_event_log
{
    // Структура для хранения одной записи
    struct LogEntry
    {
        public DateTime Timestamp;
        public string Level;
        public string Category;
        public string Message;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Обратите внимание: имя файла из задания
            string[] lines = File.ReadAllLines("event_server.log");

            LogEntry[] entries = ParseLog(lines);

            // Пример проверки работы (можете закомментировать)
            Console.WriteLine($"Всего записей: {entries.Length}");
            Console.WriteLine($"Предупреждений (Warning): {CountByLevel(entries, "Warning")}");
            Console.WriteLine($"Статус: {GetServerStatus(entries)}");
        }

        private static LogEntry[] ParseLog(string[] lines)
        {
            List<LogEntry> entries = new List<LogEntry>();

            for (int i = 0; i < lines.Length; i++)
            {
                int firstOpenBracket = lines[i].IndexOf('[');
                int firstCloseBracket = lines[i].IndexOf(']', firstOpenBracket);
                int secondOpenBracket = lines[i].IndexOf('[', firstCloseBracket);
                int secondCloseBracket = lines[i].IndexOf(']', secondOpenBracket);

                LogEntry entry = new LogEntry();
                entry.Level = lines[i].Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
                entry.Category = lines[i].Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
                entry.Message = lines[i].Substring(secondCloseBracket + 2);
                entry.Timestamp = DateTime.Parse(lines[i].Substring(0, 23));

                entries.Add(entry);
            }

            return entries.ToArray();
        }

        // === УНИВЕРСАЛЬНЫЙ ФИЛЬТР (Рефакторинг) ===
        private static LogEntry[] Filter(LogEntry[] entries, Func<LogEntry, bool> condition)
        {
            List<LogEntry> result = new List<LogEntry>();
            for (int i = 0; i < entries.Length; i++)
            {
                if (condition(entries[i]))
                {
                    result.Add(entries[i]);
                }
            }
            return result.ToArray();
        }

        private static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
        {
            return Filter(entries, entry => entry.Timestamp.Date == date.Date);
        }

        private static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
        {
            return Filter(entries, entry => entry.Level == level);
        }

        private static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
        {
            return Filter(entries, entry => entry.Category == category);
        }

        private static LogEntry[] Search(LogEntry[] entries, string text)
        {
            return Filter(entries, entry => entry.Message.ToLower().Contains(text.ToLower()));
        }

        private static int CountByLevel(LogEntry[] entries, string level)
        {
            int count = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    count++;
                }
            }
            return count;
        }

        private static string GetServerStatus(LogEntry[] entries)
        {
            bool hasErrors = false;

            for (int i = 0; i < entries.Length; i++)
            {
                // Если есть Fatal категории Server — сразу возвращаем критическую ошибку с текстом из лога
                if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
                {
                    return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен: " + entries[i].Message;
                }
                // Запоминаем, что есть другие ошибки
                if (entries[i].Level == "Error" || entries[i].Level == "Fatal")
                {
                    hasErrors = true;
                }
            }

            if (hasErrors)
            {
                return "Есть ошибки: требуется проверка";
            }

            return "Сервер работает штатно";
        }
    }
}
