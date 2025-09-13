using System;

class Program
{
    static void Main()
    {
        string correctPassword = "12345";
        int attempts = 5;

        while (attempts > 0)
        {
            Console.Write("Введите пароль: ");
            string input = Console.ReadLine();

            if (input == correctPassword)
            {
                Console.WriteLine("Добро пожаловать");
                return;
            }
            else
            {
                attempts--;
                Console.WriteLine("Неверный пароль. Осталось попыток: " + attempts);
            }
        }

        Console.WriteLine("Попытки закончились. Программа завершена.");
    }
}