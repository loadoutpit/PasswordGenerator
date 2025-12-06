

using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Secure Password Generator ---");
        
        int length = GetInput("Enter password length (8-128): ", 8, 128);
        bool useSpecial = GetYesNo("Include special characters? (y/n): ");
        bool useNumbers = GetYesNo("Include numbers? (y/n): ");

        string password = GeneratePassword(length, useSpecial, useNumbers);
        
        Console.WriteLine($"\nGenerated Password: {password}");
        Console.WriteLine($"Entropy Strength: {(length > 12 ? "High" : "Moderate")}");
    }

    static string GeneratePassword(int length, bool useSpecial, bool useNumbers)
    {
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "0123456789";
        const string special = "!@#$%^&*()_-+=<>?";

        StringBuilder charSet = new StringBuilder(lower + upper);
        if (useNumbers) charSet.Append(digits);
        if (useSpecial) charSet.Append(special);

        Random random = new Random();
        char[] password = new char[length];
        string chars = charSet.ToString();

        // Гарантируем наличие хотя бы одного символа из выбранных категорий
        password[0] = lower[random.Next(lower.Length)];
        password[1] = upper[random.Next(upper.Length)];
        int filled = 2;

        if (useNumbers) password[filled++] = digits[random.Next(digits.Length)];
        if (useSpecial) password[filled++] = special[random.Next(special.Length)];

        // Заполняем остальные случайным образом
        for (int i = filled; i < length; i++)
        {
            password[i] = chars[random.Next(chars.Length)];
        }

        // Перемешиваем результат (Fisher-Yates shuffle)
        for (int i = 0; i < length; i++)
        {
            int k = random.Next(i, length);
            (password[i], password[k]) = (password[k], password[i]);
        }

        return new string(password);
    }

    static int GetInput(string prompt, int min, int max)
    {
        int val;
        do
        {
            Console.Write(prompt);
        } while (!int.TryParse(Console.ReadLine(), out val) || val < min || val > max);
        return val;
    }

    static bool GetYesNo(string prompt)
    {
        Console.Write(prompt);
        var key = Console.ReadKey().Key;
        Console.WriteLine();
        return key == ConsoleKey.Y;
    }
}
