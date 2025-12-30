using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Словарь
        Dictionary<string, int> products = new Dictionary<string, int>
        {
            { "Молоко", 60 },
            { "Хлеб", 30 },
            { "Яйца", 80 },
            { "Сыр", 100 },
            { "Колбаса", 120 },
            { "Сахар", 25 },
            { "Картофель", 50 },
            { "Сок", 75 }
        };

        Dictionary<string, int> cart = new Dictionary<string, int> ();
        foreach (var product in products)
        {
            cart.Add(product.Key, 0);
        }
        int choice;
        int totalPrice = 0;

        do
        {
            Console.WriteLine("\nМагазин");
            Console.WriteLine("------------------------------------");
            int i = 1;
            foreach (var product in products)
            {
                Console.WriteLine($"{i++}. {product.Key} - {product.Value} р.");
            }
            Console.WriteLine($"\n{products.Count + 1}. Завершить покупку");
            Console.WriteLine("------------------------------------");
            Console.Write("Выберите товар (введите номер): ");

            if (int.TryParse(Console.ReadLine(), out choice))
            {
                if (choice >= 1 && choice <= products.Count)
                {
                    string productName = products.ElementAt(choice - 1).Key;
                    cart[productName]++;
                    totalPrice += products[productName];
                    Console.WriteLine($"Товар {productName} добавлен в корзину.");
                }
                else if (choice != products.Count + 1)
                {
                    Console.WriteLine("Неверный номер товара.");
                }
            }
            else
            {
                Console.WriteLine("Некорректный ввод.");
            }
        } while (choice != products.Count + 1);

        if (cart.All(item => item.Value == 0))
        {
            Console.WriteLine("\nВаша корзина пуста!");
        }
        else
        {
            Console.WriteLine("\nВаша корзина:");
            foreach (var item in cart)
            {
                if (item.Value > 0)
                {
                    Console.WriteLine($"{item.Key} x{item.Value} - {item.Value * products[item.Key]} рублей");
                }
            }
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Сумма: {totalPrice} рублей");
            Console.WriteLine("------------------------------------");

            string path = "A:\\Programs\\2_Microsoft_Visual_Studio\\Projects\\n6\\cheque.txt";

            using (StreamWriter sw = new StreamWriter(path, false, System.Text.Encoding.Default))
            {
                sw.WriteLine("------------------------------------");
                sw.WriteLine("Чек");
                sw.WriteLine("------------------------------------");
                foreach (var item in cart)
                {
                    if (item.Value > 0)
                    {
                        sw.WriteLine($"{item.Key} x{item.Value} - {item.Value * products[item.Key]} р.");
                    }
                }
                sw.WriteLine("------------------------------------");
                sw.WriteLine($"Сумма: {totalPrice} рублей");
                sw.WriteLine("------------------------------------");
            }
            Console.WriteLine($"Чек сохранен в файл {path}");
        }
    }
}