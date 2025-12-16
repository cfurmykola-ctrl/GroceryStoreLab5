using System;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
    static string productFile = "products.csv";
    static string usersFile = "users.csv";

    struct Product
    {
        public int Id;
        public string Title;
        public double Price;
        public int Quantity;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        InitFiles();

        if (!Login())
            return;

        ShowIntro();

        while (true)
            MainMenu();
    }

    // ================= ІНІЦІАЛІЗАЦІЯ ФАЙЛІВ =================

    static void InitFiles()
    {
        if (!File.Exists(productFile))
            File.WriteAllText(productFile, "Id,Title,Price,Quantity\n");

        if (!File.Exists(usersFile))
            File.WriteAllText(usersFile, "Id,Login,Password\n1,Pashca Zamachau,12345\n");
    }

    // ================= АВТОРИЗАЦІЯ =================

    static bool Login()
    {
        int attempts = 3;

        while (attempts-- > 0)
        {
            Console.Clear();
            Console.WriteLine($"Залишилось спроб: {attempts + 1}");
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            foreach (var line in File.ReadAllLines(usersFile).Skip(1))
            {
                var p = line.Split(',');
                if (p.Length != 3) continue;

                if (p[1] == login && p[2] == pass)
                {
                    Console.WriteLine("Вхід успішний!");
                    Console.ReadKey();
                    return true;
                }
            }

            Console.WriteLine("Невірні дані!");
            Console.ReadKey();
        }
        return false;
    }

    // ================= ГОЛОВНЕ МЕНЮ =================

    static void MainMenu()
    {
        Console.Clear();
        Console.WriteLine("ГОЛОВНЕ МЕНЮ:");
        Console.WriteLine("1. Товари");
        Console.WriteLine("2. Клієнти (у розробці)");
        Console.WriteLine("3. Замовлення");
        Console.WriteLine("4. Пошук");
        Console.WriteLine("5. Статистика");
        Console.WriteLine("6. Вихід");

        int ch = (int)GetNumber("Виберіть пункт: ");

        switch (ch)
        {
            case 1: ProductMenu(); break;
            case 2:
                Console.WriteLine("Клієнти — у розробці...");
                Console.ReadKey();
                break;
            case 3: OrderMenu(); break;
            case 4: SearchProduct(); break;
            case 5: ShowStatistics(); break;
            case 6: Environment.Exit(0); break;
        }
    }

    // ================= МЕНЮ ТОВАРІВ =================

    static void ProductMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Додати товар");
            Console.WriteLine("2. Переглянути");
            Console.WriteLine("3. Видалити");
            Console.WriteLine("4. Назад");

            int ch = (int)GetNumber("Виберіть: ");

            if (ch == 1) AddProduct();
            else if (ch == 2) ShowProducts();
            else if (ch == 3) DeleteProduct();
            else if (ch == 4) return;
        }
    }

    // ================= CRUD =================

    static void AddProduct()
    {
        Console.Clear();
        Console.Write("Назва: ");
        string title = Console.ReadLine();
        double price = GetNumber("Ціна: ");
        int qty = (int)GetNumber("Кількість: ");

        int id = GenerateId(productFile);
        File.AppendAllText(productFile, $"{id},{title},{price},{qty}\n");

        Console.WriteLine("Товар додано!");
        Console.ReadKey();
    }

    static void ShowProducts()
    {
        Console.Clear();
        Console.WriteLine("ID | Назва | Ціна | Кількість");

        foreach (var line in File.ReadAllLines(productFile).Skip(1))
        {
            var p = line.Split(',');
            if (p.Length != 4) continue;
            Console.WriteLine($"{p[0]} | {p[1]} | {p[2]} | {p[3]}");
        }
        Console.ReadKey();
    }

    static void DeleteProduct()
    {
        ShowProducts();
        int id = (int)GetNumber("ID для видалення: ");

        var lines = File.ReadAllLines(productFile)
                        .Where(l => !l.StartsWith(id + ","))
                        .ToArray();

        File.WriteAllLines(productFile, lines);
        Console.WriteLine("Товар видалено!");
        Console.ReadKey();
    }

    // ================= ЗАМОВЛЕННЯ =================

    static void OrderMenu()
    {
        var lines = File.ReadAllLines(productFile).ToList();
        double total = 0;

        for (int i = 1; i < lines.Count; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length != 4) continue;

            int qty = (int)GetNumber($"Скільки '{p[1]}' (0–{p[3]}): ");

            if (int.TryParse(p[3], out int stock) && qty <= stock)
            {
                total += qty * double.Parse(p[2]);
                p[3] = (stock - qty).ToString();
                lines[i] = string.Join(",", p);
            }
        }

        File.WriteAllLines(productFile, lines);
        Console.WriteLine($"Сума замовлення: {total} грн");
        Console.ReadKey();
    }

    // ================= ПОШУК =================

    static void SearchProduct()
    {
        Console.Clear();
        Console.Write("Пошук: ");
        string q = Console.ReadLine().ToLower();

        bool found = false;
        foreach (var l in File.ReadAllLines(productFile).Skip(1))
        {
            if (l.ToLower().Contains(q))
            {
                Console.WriteLine(l);
                found = true;
            }
        }

        if (!found) Console.WriteLine("Нічого не знайдено");
        Console.ReadKey();
    }

    // ================= СТАТИСТИКА =================

    static void ShowStatistics()
    {
        double total = 0;

        foreach (var l in File.ReadAllLines(productFile).Skip(1))
        {
            var p = l.Split(',');
            if (p.Length != 4) continue;

            if (double.TryParse(p[2], out double price) &&
                int.TryParse(p[3], out int qty))
                total += price * qty;
        }

        Console.WriteLine($"Загальна вартість складу: {total} грн");
        Console.ReadKey();
    }

    // ================= ДОПОМІЖНІ =================

    static int GenerateId(string path)
    {
        int max = 0;
        foreach (var l in File.ReadAllLines(path).Skip(1))
        {
            var p = l.Split(',');
            if (int.TryParse(p[0], out int id) && id > max)
                max = id;
        }
        return max + 1;
    }

    static double GetNumber(string msg)
    {
        Console.Write(msg);
        if (!double.TryParse(Console.ReadLine(), out double n) || n < 0)
            return GetNumber(msg);
        return n;
    }

    static void ShowIntro()
    {
        Console.Clear();
        Console.WriteLine("===== GroceryStore =====");
    }
}
