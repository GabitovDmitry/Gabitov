using System;
using System.IO;

namespace sem_1_lab_06_realtime_monitor
{
    internal class Program
    {
        // Массивы для хранения последних 20 измерений
        static int[] cpuHistory = new int[20];
        static int[] ramHistory = new int[20];
        static int[] tempHistory = new int[20];

        static void Main()
        {
            // Для проверки без ожидания можно раскомментировать строку ниже:
            // TestWithFile("measurements.txt");
            // return;

            var monitor = new ServerMonitor();
            monitor.DataReceived += OnDataReceived;
            monitor.Start();

            Console.WriteLine("Мониторинг запущен. Нажмите Enter для выхода...");
            Console.ReadLine();

            monitor.Stop();
        }

        // Метод, вызываемый библиотекой каждую секунду
        private static void OnDataReceived(double cpu, double ram, double temperature)
        {
            // Округляем до целых процентов
            int c = (int)Math.Round(cpu);
            int r = (int)Math.Round(ram);
            int t = (int)Math.Round(temperature);

            // Сохраняем в историю (сдвигаем массив)
            SaveMeasurement(cpuHistory, c);
            SaveMeasurement(ramHistory, r);
            SaveMeasurement(tempHistory, t);

            RenderScreen(c, r, t);
        }

        // Сдвиг массива влево и добавление нового элемента в конец
        private static void SaveMeasurement(int[] arr, int newValue)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                arr[i] = arr[i + 1];
            }
            arr[arr.Length - 1] = newValue;
        }

        // Отрисовка экрана
        private static void RenderScreen(int cpu, int ram, int temp)
        {
            // Вместо Console.Clear() используем возврат каретки в начало, чтобы не было мерцания
            Console.SetCursorPosition(0, 0);

            Console.WriteLine($"=== МОНИТОРИНГ СЕРВЕРА В РЕАЛЬНОМ ВРЕМЕНИ ===");
            Console.WriteLine($"Последние 20 измерений: {cpuHistory[19]}% | {ramHistory[19]}% | {tempHistory[19]}°C\n");

            DrawBar("CPU ", cpu, 100);
            DrawBar("RAM ", ram, 100);
            DrawBar("TEMP", temp, 100); // Для температуры тоже берем 100 как максимум шкалы

            Console.WriteLine("\nНажмите Enter для выхода...");
        }

        // Отрисовка горизонтального графика шириной 20 символов
        private static void DrawBar(string label, int value, int maxValue)
        {
            // Вычисляем, сколько символов закрашено (от 0 до 20)
            int filledChars = (int)Math.Round((double)value / maxValue * 20);
            if (filledChars > 20) filledChars = 20;
            if (filledChars < 0) filledChars = 0;

            Console.Write($"{label}: [");
            for (int i = 0; i < 20; i++)
            {
                if (i < filledChars)
                    Console.Write("#");
                else
                    Console.Write(".");
            }
            Console.WriteLine($"] {value,3}%");
        }

        // Метод для тестирования из файла (по заданию)
        private static void TestWithFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                int c = int.Parse(parts[0]);
                int r = int.Parse(parts[1]);
                int t = int.Parse(parts[2]);

                SaveMeasurement(cpuHistory, c);
                SaveMeasurement(ramHistory, r);
                SaveMeasurement(tempHistory, t);

                RenderScreen(c, r, t);
                System.Threading.Thread.Sleep(1000); // Пауза для наглядности
            }
        }
    }
}