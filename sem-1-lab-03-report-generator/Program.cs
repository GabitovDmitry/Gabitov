using System;
using System.IO;

namespace sem_1_lab_03_report_generator
{
    internal class Program
    {
        static void Main()
        {
            // Читаем файл построчно
            string[] lines = File.ReadAllLines("event_server.log");

            // Получаем данные через методы
            DateTime date = GetEventDate(lines);
            string winner = GetWinner(lines);
            int points = GetWinnerPoints(lines, winner);
            string item = GetEventItem(lines, winner);
            string consolation = GetConsolationReward(lines);
            int warnings = CountOccurrences(lines, "[Warning]");
            int errors = CountOccurrences(lines, "[Error]");

            // Выводим готовый отчёт
            Console.WriteLine("# Итоги события: Восстание Ледяного Пламени\n");
            Console.WriteLine($"Дата: {date:dd.MM.yyyy}");
            Console.WriteLine($"Победитель: {winner}");
            Console.WriteLine($"Очки победителя: {points}");
            Console.WriteLine($"Ивентовый предмет: {item}");
            Console.WriteLine(consolation);
            Console.WriteLine($"Предупреждений во время события: {warnings}");
            Console.WriteLine($"Ошибок во время события: {errors}");
        }

        // Получение даты из строки начала события
        private static DateTime GetEventDate(string[] lines)
        {
            foreach (string line in lines)
            {
                if (line.Contains("Событие началось:"))
                {
                    // Берем первые 10 символов (yyyy-MM-dd)
                    return DateTime.Parse(line.Substring(0, 10));
                }
            }
            return DateTime.MinValue;
        }

        // Поиск победителя
        private static string GetWinner(string[] lines)
        {
            foreach (string line in lines)
            {
                if (line.Contains("объявлены победителями события"))
                {
                    int msgStart = line.IndexOf("] ") + 2;
                    string message = line.Substring(msgStart);
                    int winnerEnd = message.IndexOf(" объявлены победителями");
                    return message.Substring(0, winnerEnd);
                }
            }
            return "Неизвестно";
        }

        // Поиск очков победителя
        private static int GetWinnerPoints(string[] lines, string winner)
        {
            string searchText = $"{winner} получили ";
            foreach (string line in lines)
            {
                if (line.Contains(searchText) && line.Contains("очков события"))
                {
                    int msgStart = line.IndexOf("] ") + 2;
                    string message = line.Substring(msgStart);

                    int start = message.IndexOf(searchText) + searchText.Length;
                    int end = message.IndexOf(" очков", start);

                    string pointsStr = message.Substring(start, end - start);
                    return int.Parse(pointsStr);
                }
            }
            return 0;
        }

        // Поиск ивентового предмета
        private static string GetEventItem(string[] lines, string winner)
        {
            string searchText = $"{winner} получили ивентовый предмет:";
            foreach (string line in lines)
            {
                if (line.Contains(searchText))
                {
                    int start = line.IndexOf(searchText) + searchText.Length;
                    return line.Substring(start).Trim();
                }
            }
            return "Нет";
        }

        // Поиск утешительной награды
        private static string GetConsolationReward(string[] lines)
        {
            foreach (string line in lines)
            {
                if (line.Contains("утешительную награду:"))
                {
                    int msgStart = line.IndexOf("] ") + 2;
                    string message = line.Substring(msgStart);

                    int splitIndex = message.IndexOf(" получили утешительную награду: ");
                    string clan = message.Substring(0, splitIndex);
                    string reward = message.Substring(splitIndex + " получили утешительную награду: ".Length);

                    return $"Утешительная награда {clan}: {reward}";
                }
            }
            return "Нет данных";
        }

        // Подсчет предупреждений или ошибок
        private static int CountOccurrences(string[] lines, string level)
        {
            int count = 0;
            bool isEventRunning = false;

            foreach (string line in lines)
            {
                // Включаем фильтр только после старта события
                if (line.Contains("Событие началось:")) isEventRunning = true;

                if (isEventRunning && line.Contains(level))
                {
                    count++;
                }

                // Выключаем фильтр после окончания события
                if (line.Contains("закрыто")) isEventRunning = false;
            }
            return count;
        }
    }
}