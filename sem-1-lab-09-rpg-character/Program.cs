using System;
using System.IO;

namespace sem_1_lab_09_rpg_character
{
    public class RPGCharacter
    {
        // readonly поля - задаются только в конструкторе и никогда не меняются
        private readonly string _name;
        private readonly int _maxHealth;
        private readonly string _charClass;

        // Обычные поля (закрыты от прямого доступа)
        private int _health;
        private int _level;
        private int _experience;
        private int _gold;
        private int _strength;
        private int _defense;

        // Свойства только для чтения (чтобы мы могли получать значения извне, но не менять их напрямую)
        public string Name => _name;
        public string CharClass => _charClass;
        public int MaxHealth => _maxHealth;
        public int Health => _health;
        public int Level => _level;
        public int Experience => _experience;
        public int Gold => _gold;
        public int Strength => _strength;
        public int Defense => _defense;

        // Конструктор
        public RPGCharacter(string name, string charClass, int maxHealth, int level, int exp, int gold, int strength, int defense)
        {
            // Проверка имени на пустоту (Исключение 1)
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя персонажа не может быть пустым!");

            // Проверка здоровья
            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля!");

            _name = name;
            _charClass = charClass;
            _maxHealth = maxHealth;

            // Здоровье при создании всегда полное
            _health = maxHealth;

            _level = level;
            _experience = exp;
            _gold = gold;
            _strength = strength;
            _defense = defense;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0) throw new ArgumentException("Урон не может быть отрицательным!");

            _health -= damage;
            if (_health < 0) _health = 0; // Здоровье не может уйти в минус
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentException("Количество лечения не может быть отрицательным!");

            _health += amount;
            if (_health > _maxHealth) _health = _maxHealth; // Здоровье не может превысить максимум
        }

        public void AddExperience(int amount)
        {
            if (amount < 0) throw new ArgumentException("Опыт не может быть отрицательным!");
            _experience += amount;
        }

        public void AddGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Золото не может быть отрицательным!");
            _gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Количество золота для траты не может быть отрицательным!");

            // Исключение, если не хватает денег
            if (amount > _gold)
                throw new InvalidOperationException("Недостаточно золота для совершения покупки!");

            _gold -= amount;
        }

        public void LevelUp()
        {
            _level++;
            Console.WriteLine($"Поздравляем! {_name} достиг {_level} уровня!");
        }

        public void PrintInfo()
        {
            Console.WriteLine("\n--- ИНФОРМАЦИЯ О ПЕРСОНАЖЕ ---");
            Console.WriteLine($"Имя:      {_name} ({_charClass})");
            Console.WriteLine($"Уровень:  {_level}");
            Console.WriteLine($"Здоровье: {_health} / {_maxHealth}");
            Console.WriteLine($"Опыт:     {_experience}");
            Console.WriteLine($"Золото:   {_gold}");
            Console.WriteLine($"Сила:     {_strength}");
            Console.WriteLine($"Защита:   {_defense}");
            Console.WriteLine("------------------------------\n");
        }
    }

    internal class Program
    {
        static void Main()
        {
            string path = "character.txt";
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл character.txt не найден!");
                return;
            }

            // Чтение и парсинг файла
            string line = File.ReadAllText(path).Trim();
            string[] parts = line.Split('|');

            if (parts.Length < 8)
            {
                Console.WriteLine("Ошибка: неверный формат файла (ожидается 8 параметров через |).");
                return;
            }

            RPGCharacter player = null;

            try
            {
                // Создаем персонажа. Если имя пустое или макс.здоровье <= 0, вылетит исключение
                player = new RPGCharacter(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[3]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]),
                    int.Parse(parts[7])
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании персонажа: {ex.Message}");
                return;
            }

            // Главный цикл меню
            while (true)
            {
                Console.WriteLine("1 - Показать информацию о персонаже");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите команду: ");

                string cmd = Console.ReadLine();
                Console.Clear();

                // Блок try-catch ловит ошибки, которые могут выбросить методы персонажа
                try
                {
                    switch (cmd)
                    {
                        case "1":
                            player.PrintInfo();
                            break;
                        case "2":
                            Console.Write("Введите количество полученного урона: ");
                            player.TakeDamage(int.Parse(Console.ReadLine()));
                            Console.WriteLine("Урон получен.");
                            break;
                        case "3":
                            Console.Write("Введите количество восстанавливаемого здоровья: ");
                            player.Heal(int.Parse(Console.ReadLine()));
                            Console.WriteLine("Здоровье восстановлено.");
                            break;
                        case "4":
                            Console.Write("Введите количество получаемого опыта: ");
                            player.AddExperience(int.Parse(Console.ReadLine()));
                            Console.WriteLine("Опыт получен.");
                            break;
                        case "5":
                            Console.Write("Введите количество полученного золота: ");
                            player.AddGold(int.Parse(Console.ReadLine()));
                            Console.WriteLine("Золото получено.");
                            break;
                        case "6":
                            Console.Write("Введите количество золота для траты: ");
                            player.SpendGold(int.Parse(Console.ReadLine()));
                            Console.WriteLine("Золото успешно потрачено.");
                            break;
                        case "7":
                            player.LevelUp();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: вы ввели не число!");
                }
                catch (ArgumentException ex)
                {
                    // Ловим ошибки неверных аргументов (например, отрицательный урон)
                    Console.WriteLine($"Ошибка ввода данных: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    // Ловим ошибки логики (например, попытка потратить больше денег, чем есть)
                    Console.WriteLine($"Действие невозможно: {ex.Message}");
                }
            }
        }
    }
}