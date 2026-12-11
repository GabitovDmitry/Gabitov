using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace game_save_manager
{
    public class Position
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }

    public class SaveEntry
    {
        public string Name { get; set; }

        [JsonProperty("file")]
        public string FileName { get; set; }

        public DateTime UpdatedAt { get; set; }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            string indexPath = "index.json";
            string savesDirectory = "saves";
            string backupsDirectory = "backups";

            // Загрузка индекса. Если null - программа корректно завершается
            List<SaveEntry> index = LoadIndex(indexPath);
            if (index == null)
            {
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ УПРАВЛЕНИЯ СОХРАНЕНИЯМИ ===");
                Console.WriteLine("1. Показать список сохранений");
                Console.WriteLine("2. Посмотреть данные сохранения");
                Console.WriteLine("3. Изменить данные персонажа");
                Console.WriteLine("4. Создать резервную копию");
                Console.WriteLine("5. Восстановить резервную копию");
                Console.WriteLine("6. Удалить сохранение");
                Console.WriteLine("7. Выйти");
                Console.Write("Выберите команду: ");

                string command = Console.ReadLine();

                switch (command)
                {
                    case "1":
                        foreach (SaveEntry saves in index)
                        {
                            Console.WriteLine($"Имя: {saves.Name} | Файл: {saves.FileName} | Изменен: {saves.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
                        }
                        break;

                    case "2":
                        Console.Write("Введите имя сохранения: ");
                        SaveEntry tempSave = FindByName(index, Console.ReadLine());
                        if (tempSave != null)
                        {
                            SaveData save = LoadSave(savesDirectory, tempSave);
                            if (save != null)
                            {
                                PrintSave(tempSave, save);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Сохранение не найдено!");
                        }
                        break;

                    case "3":
                        Console.Write("Введите имя сохранения: ");
                        tempSave = FindByName(index, Console.ReadLine());
                        if (tempSave == null)
                        {
                            Console.WriteLine("Сохранение не найдено!");
                            break;
                        }

                        SaveData saveToEdit = LoadSave(savesDirectory, tempSave);
                        if (saveToEdit == null) break;

                        // Защита от пустых объектов в JSON
                        if (saveToEdit.Position == null) saveToEdit.Position = new Position();
                        if (saveToEdit.Inventory == null) saveToEdit.Inventory = new List<string>();

                        Console.WriteLine($"Карта ({saveToEdit.Map}), (Enter - пропустить):");
                        string input = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(input)) saveToEdit.Map = input;

                        Console.WriteLine($"Координата X ({saveToEdit.Position.X}), (Enter - пропустить):");
                        input = Console.ReadLine();
                        if (int.TryParse(input, out int x)) saveToEdit.Position.X = x;
                        else if (!string.IsNullOrWhiteSpace(input)) Console.WriteLine("Ошибка: введено не число!");

                        Console.WriteLine($"Координата Y ({saveToEdit.Position.Y}), (Enter - пропустить):");
                        input = Console.ReadLine();
                        if (int.TryParse(input, out int y)) saveToEdit.Position.Y = y;
                        else if (!string.IsNullOrWhiteSpace(input)) Console.WriteLine("Ошибка: введено не число!");

                        Console.WriteLine($"Здоровье ({saveToEdit.Health}), (Enter - пропустить):");
                        input = Console.ReadLine();
                        if (int.TryParse(input, out int health)) saveToEdit.Health = health;
                        else if (!string.IsNullOrWhiteSpace(input)) Console.WriteLine("Ошибка: введено не число!");

                        Console.WriteLine("Инвентарь:");
                        for (int i = 0; i < saveToEdit.Inventory.Count; i++)
                        {
                            Console.WriteLine($"Предмет '{saveToEdit.Inventory[i]}' (Enter - оставить, или введите новый):");
                            input = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(input)) saveToEdit.Inventory[i] = input;
                        }

                        SaveGame(savesDirectory, tempSave, saveToEdit);
                        tempSave.UpdatedAt = DateTime.Now;
                        SaveIndex(indexPath, index);
                        Console.WriteLine("Сохранение успешно обновлено!");
                        break;

                    case "4":
                        Console.Write("Введите имя сохранения для бэкапа: ");
                        tempSave = FindByName(index, Console.ReadLine());
                        if (tempSave != null) CreateBackup(savesDirectory, backupsDirectory, tempSave);
                        else Console.WriteLine("Сохранение не найдено!");
                        break;

                    case "5":
                        Console.Write("Введите имя сохранения для восстановления: ");
                        tempSave = FindByName(index, Console.ReadLine());
                        if (tempSave != null) RestoreBackup(savesDirectory, backupsDirectory, tempSave);
                        else Console.WriteLine("Сохранение не найдено!");
                        break;

                    case "6":
                        Console.Write("Введите имя сохранения для удаления: ");
                        tempSave = FindByName(index, Console.ReadLine());
                        if (tempSave != null) DeleteSave(savesDirectory, indexPath, index, tempSave);
                        else Console.WriteLine("Сохранение не найдено!");
                        break;

                    case "7":
                        Console.WriteLine("Выход из программы. До встречи!");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Попробуйте снова.");
                        break;
                }
            }
        }

        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            if (!File.Exists(indexPath))
            {
                Console.WriteLine("Ошибка: Файл index.json не найден!");
                return null;
            }

            try
            {
                string json = File.ReadAllText(indexPath);
                return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении индекса: {ex.Message}");
                return null;
            }
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            string fullPath = Path.Combine(savesDirectory, entry.FileName);
            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"Ошибка: Файл сохранения {entry.FileName} не найден!");
                return null;
            }

            try
            {
                string json = File.ReadAllText(fullPath);
                return JsonConvert.DeserializeObject<SaveData>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в формате JSON файла {entry.FileName}: {ex.Message}");
                return null;
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.WriteLine("\n--- ДАННЫЕ СОХРАНЕНИЯ ---");
            Console.WriteLine($"Имя сохранения: {entry.Name}");
            Console.WriteLine($"Имя персонажа:  {save.Character}");
            Console.WriteLine($"Карта:          {save.Map}");
            Console.WriteLine($"Позиция:        X={save.Position?.X}, Y={save.Position?.Y}");
            Console.WriteLine($"Здоровье:       {save.Health}");
            Console.WriteLine("Инвентарь:");
            if (save.Inventory != null && save.Inventory.Count > 0)
            {
                foreach (string item in save.Inventory) Console.WriteLine($" - {item}");
            }
            else
            {
                Console.WriteLine(" - Пусто");
            }
            Console.WriteLine("-------------------------");
        }

        public static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            foreach (SaveEntry entry in entries)
            {
                if (entry.Name.ToLower() == name.ToLower()) return entry;
            }
            return null;
        }

        public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            Directory.CreateDirectory(savesDirectory);
            string fullPath = Path.Combine(savesDirectory, entry.FileName);
            string json = JsonConvert.SerializeObject(save, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(fullPath, json);
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = Newtonsoft.Json.Formatting.Indented,
                DateFormatString = "yyyy-MM-ddTHH:mm:ss"
            };

            string json = JsonConvert.SerializeObject(entries, settings);
            File.WriteAllText(indexPath, json);
        }

        public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            Directory.CreateDirectory(backupsDirectory);
            string sourcePath = Path.Combine(savesDirectory, entry.FileName);
            string destinationPath = Path.Combine(backupsDirectory, entry.FileName);

            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destinationPath, overwrite: true);
                Console.WriteLine("Резервная копия успешно создана!");
            }
            else
            {
                Console.WriteLine("Ошибка: Исходный файл сохранения не найден!");
            }
        }

        public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            Directory.CreateDirectory(savesDirectory);
            string sourcePath = Path.Combine(backupsDirectory, entry.FileName);
            string destinationPath = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destinationPath, overwrite: true);
                Console.WriteLine("Сохранение успешно восстановлено из резервной копии!");
            }
            else
            {
                Console.WriteLine("Ошибка: Резервная копия не найдена!");
            }
        }

        public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(path))
            {
                File.Delete(path);
                Console.WriteLine("Файл сохранения удален.");
            }
            else
            {
                Console.WriteLine("Файл сохранения отсутствовал, но удален из индекса.");
            }

            entries.Remove(entry);
            SaveIndex(indexPath, entries);
        }
    }
}