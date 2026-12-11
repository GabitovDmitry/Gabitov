using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        public string Login { get; set; }
        public int Level { get; set; }
        public int Health { get; set; }
        public bool IsOnline { get; set; }

        public Player(string login, int level, int health, bool isOnline)
        {
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }

        public void PrintInfo()
        {
            string status = IsOnline ? "В сети" : "Не в сети";
            Console.WriteLine($"Логин: {Login,-15} | Уровень: {Level,-3} | Здоровье: {Health,-3} | Статус: {status}");
        }
    }

    internal class Program
    {
        // Две разные коллекции для разных задач
        static List<Player> playersList = new List<Player>();
        static Dictionary<string, Player> playersDict = new Dictionary<string, Player>();

        static void Main()
        {
            LoadPlayers("players.csv");

            while (true)
            {
                Console.WriteLine("\n=== ИГРОВОЙ СЕРВЕР ===");
                Console.WriteLine("1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока по логину");
                Console.WriteLine("5 - Изменить характеристики игрока");
                Console.WriteLine("6 - Тест производительности (List vs Dictionary)");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите команду: ");

                string cmd = Console.ReadLine();
                Console.Clear();

                switch (cmd)
                {
                    case "1": AddPlayer(); break;
                    case "2": DisconnectPlayer(); break;
                    case "3": ShowAllPlayers(); break;
                    case "4": FindPlayer(); break;
                    case "5": EditPlayer(); break;
                    case "6": RunPerformanceTest(); break;
                    case "0": return;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
        }

        static void LoadPlayers(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден. База пуста.");
                return;
            }

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    var player = new Player(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), bool.Parse(parts[3]));

                    playersList.Add(player);
                    playersDict[player.Login] = player; // Добавляем в словарь
                }
            }
            Console.WriteLine($"Загружено игроков из файла: {playersList.Count}");
        }

        static void AddPlayer()
        {
            Console.Write("Введите логин: ");
            string login = Console.ReadLine();

            // Благодаря Dictionary проверка на уникальность занимает мгновение (O(1))
            if (playersDict.ContainsKey(login))
            {
                Console.WriteLine("Ошибка: Игрок с таким логином уже существует!");
                return;
            }

            Console.Write("Введите уровень: ");
            int level = int.Parse(Console.ReadLine());
            Console.Write("Введите здоровье: ");
            int health = int.Parse(Console.ReadLine());

            var newPlayer = new Player(login, level, health, true);

            // Добавляем в обе коллекции
            playersList.Add(newPlayer);
            playersDict.Add(login, newPlayer);

            Console.WriteLine("Игрок успешно подключен.");
        }

        static void DisconnectPlayer()
        {
            Console.Write("Введите логин для отключения: ");
            string login = Console.ReadLine();

            // Ищем в словаре (быстро)
            if (playersDict.TryGetValue(login, out Player player))
            {
                // Удаляем из обеих коллекций
                playersDict.Remove(login);
                playersList.Remove(player); // List.Remove ищет по ссылке на объект
                Console.WriteLine("Игрок удален с сервера.");
            }
            else
            {
                Console.WriteLine("Игрок не найден.");
            }
        }

        static void ShowAllPlayers()
        {
            Console.WriteLine("--- Список всех игроков ---");
            // Для вывода всех используем List, так как это упорядоченная коллекция
            foreach (var player in playersList)
            {
                player.PrintInfo();
            }
        }

        static void FindPlayer()
        {
            Console.Write("Введите логин для поиска: ");
            string login = Console.ReadLine();

            // Используем Dictionary для мгновенного поиска по ключу
            if (playersDict.TryGetValue(login, out Player player))
            {
                Console.WriteLine("Игрок найден:");
                player.PrintInfo();
            }
            else
            {
                Console.WriteLine("Игрок не найден.");
            }
        }

        static void EditPlayer()
        {
            Console.Write("Введите логин игрока для изменения: ");
            string login = Console.ReadLine();

            if (playersDict.TryGetValue(login, out Player player))
            {
                Console.Write($"Новый уровень (текущий {player.Level}): ");
                if (int.TryParse(Console.ReadLine(), out int newLevel)) player.Level = newLevel;

                Console.Write($"Новое здоровье (текущее {player.Health}): ");
                if (int.TryParse(Console.ReadLine(), out int newHealth)) player.Health = newHealth;

                Console.WriteLine("Данные обновлены. (Изменения автоматически применились и к списку!)");
            }
            else
            {
                Console.WriteLine("Игрок не найден.");
            }
        }

        static void RunPerformanceTest()
        {
            Console.WriteLine("Генерация базы из 10 000 игроков для честного теста...");
            List<Player> testList = new List<Player>();
            Dictionary<string, Player> testDict = new Dictionary<string, Player>();

            for (int i = 0; i < 10000; i++)
            {
                var p = new Player($"Player{i:D5}", 1, 100, true);
                testList.Add(p);
                testDict.Add(p.Login, p);
            }

            string searchTarget = "Player09999"; // Ищем последнего в списке
            int iterations = 10000; // Количество повторений поиска

            // Тест 1: Поиск в List
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                // List требует перебора всех элементов (O(n))
                Player found = testList.Find(p => p.Login == searchTarget);
            }
            sw.Stop();
            double listTime = sw.Elapsed.TotalMilliseconds;

            // Тест 2: Поиск в Dictionary
            sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                // Dictionary вычисляет хэш и обращается напрямую (O(1))
                Player found = testDict[searchTarget];
            }
            sw.Stop();
            double dictTime = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine($"\n--- РЕЗУЛЬТАТЫ ТЕСТА ({iterations} поисков) ---");
            Console.WriteLine($"Время поиска в List:       {listTime:F2} мс");
            Console.WriteLine($"Время поиска в Dictionary: {dictTime:F2} мс");
            Console.WriteLine($"Словарь быстрее в {(listTime / Math.Max(dictTime, 0.001)):F0} раз(а)!");
            Console.WriteLine("---------------------------------------------");
        }
    }
}