using System;

namespace Lab02
{
    public class ProgramLab
    {
        static void Main()
        {
            Console.Write("Количество игроков: ");
            int players = Convert.ToInt32(Console.ReadLine());

            Console.Write("Оперативная память (ГБ): ");
            int ram = Convert.ToInt32(Console.ReadLine());

            Console.Write("Все ошибки устранены? (да/нет): ");
            bool haveErrors = Console.ReadLine().Trim().ToLower() == "да";

            Console.Write("Сервер защищён паролем? (да/нет): ");
            bool password = Console.ReadLine().Trim().ToLower() == "да";

            Console.WriteLine();
            Console.WriteLine(CheckConfiguration(players, ram, haveErrors, password));
        }

        public static string CheckConfiguration(int PlayerCount, int ram, bool haveErrors, bool password)
        {
            if (!haveErrors)
                return "Невозможно запустить сервер: есть нерешённые ошибки";

            if (PlayerCount <= 0)
                return "Запуск невозможен: количество игроков должно быть больше нуля.";

            if (ram < 2)
                return "Запуск невозможен: серверу недостаточно оперативной памяти.";

            if (password)
                return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";

            if (PlayerCount > 100 && ram < 16)
                return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";

            return "Сервер готов к запуску.";
        }
    }
}