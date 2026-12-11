using System;
using System.IO;

namespace sem_1_lab_08_map_editor
{
    // 1. Структуры (значимые типы)
    public struct Position
    {
        public int X;
        public int Y;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public struct Cell
    {
        public char Symbol;

        public Cell(char symbol)
        {
            Symbol = symbol;
        }
    }

    public struct Player
    {
        public Position Position;
        public bool IsPlaced;
    }

    // 2. Класс (ссылочный тип)
    public class Map
    {
        public int Width;
        public int Height;
        public Cell[,] Cells;

        // Поля для хранения снимка
        private Cell[,] _snapshotCells;
        private Player _snapshotPlayer;

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new Cell[width, height];
        }

        // Загрузка из файла
        public static Map LoadFromFile(string path)
        {
            if (!File.Exists(path)) return null;

            string[] lines = File.ReadAllLines(path);
            string[] size = lines[0].Split('|');
            int width = int.Parse(size[0]);
            int height = int.Parse(size[1]);

            Map map = new Map(width, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    map.Cells[x, y] = new Cell(lines[y + 1][x]);
                }
            }
            return map;
        }

        // Вывод карты на экран
        public void Print(Player player)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    // Если игрок стоит в этой клетке, рисуем его
                    if (player.IsPlaced && player.Position.X == x && player.Position.Y == y)
                    {
                        Console.Write("P");
                    }
                    else
                    {
                        Console.Write(Cells[x, y].Symbol);
                    }
                }
                Console.WriteLine();
            }
        }

        // Изменение клетки
        public void SetCell(int x, int y, char symbol)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                Cells[x, y] = new Cell(symbol);
            }
        }

        // Создание снимка
        public void CreateSnapshot(Player player)
        {
            // .Clone() создает поверхностную копию массива. 
            // Так как Cell - структура, копируются сами значения, а не ссылки.
            _snapshotCells = (Cell[,])Cells.Clone();
            _snapshotPlayer = player;
        }

        // Восстановление снимка
        public Player RestoreSnapshot()
        {
            if (_snapshotCells != null)
            {
                Cells = (Cell[,])_snapshotCells.Clone();
                return _snapshotPlayer;
            }
            Console.WriteLine("Снимок не найден!");
            return new Player(); // Возвращаем пустого игрока
        }
    }

    internal class Program
    {
        static void Main()
        {
            // Ищем файл в папке с программой
            string path = "map.txt";
            Map map = Map.LoadFromFile(path);

            if (map == null)
            {
                Console.WriteLine("Файл map.txt не найден! Создана пустая карта 10x10.");
                map = new Map(10, 10);
                for (int y = 0; y < 10; y++)
                    for (int x = 0; x < 10; x++)
                        map.SetCell(x, y, '.');
            }

            Player player = new Player();
            // Инициализация игрока, если он уже есть на карте (ищем 'P' в map.txt)
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    if (map.Cells[x, y].Symbol == 'P')
                    {
                        player.Position = new Position(x, y);
                        player.IsPlaced = true;
                        map.SetCell(x, y, '.'); // Под игроком земля
                    }
                }
            }

            while (true)
            {
                Console.WriteLine("\n1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить игрока");
                Console.WriteLine("4 - Создать снимок карты");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("6 - Создать новую карту");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите команду: ");

                string cmd = Console.ReadLine();
                Console.Clear();

                switch (cmd)
                {
                    case "1":
                        map.Print(player);
                        break;

                    case "2":
                        Console.Write("Введите координату X: ");
                        int cx = int.Parse(Console.ReadLine());
                        Console.Write("Введите координату Y: ");
                        int cy = int.Parse(Console.ReadLine());

                        Console.WriteLine("Выберите новый тип клетки:\n1 - Земля (.)\n2 - Стена (#)\n3 - Вода (~)\n4 - Лава (^)");
                        string type = Console.ReadLine();
                        char symbol = type switch
                        {
                            "2" => '#',
                            "3" => '~',
                            "4" => '^',
                            _ => '.'
                        };
                        map.SetCell(cx, cy, symbol);
                        Console.WriteLine("Клетка изменена.");
                        break;

                    case "3":
                        Console.WriteLine("Введите новые координаты игрока:");
                        Console.Write("X: ");
                        int px = int.Parse(Console.ReadLine());
                        Console.Write("Y: ");
                        int py = int.Parse(Console.ReadLine());

                        if (px >= 0 && px < map.Width && py >= 0 && py < map.Height)
                        {
                            player.Position = new Position(px, py);
                            player.IsPlaced = true;
                            Console.WriteLine("Игрок перемещён.");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: координаты за пределами карты!");
                        }
                        break;

                    case "4":
                        map.CreateSnapshot(player);
                        Console.WriteLine("Снимок карты успешно создан.");
                        break;

                    case "5":
                        player = map.RestoreSnapshot();
                        Console.WriteLine("Снимок восстановлен.");
                        break;

                    case "6":
                        Console.Write("Введите ширину карты: ");
                        int w = int.Parse(Console.ReadLine());
                        Console.Write("Введите высоту карты: ");
                        int h = int.Parse(Console.ReadLine());
                        map = new Map(w, h);
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                map.SetCell(x, y, '.');
                        player = new Player(); // Сбрасываем игрока
                        Console.WriteLine("Новая карта создана.");
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}