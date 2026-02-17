using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_2
{
    internal class Program
    {
        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;

        static void UsSugar()
        {
            if (sugar > 0)
            {
                sugar--;
                Console.WriteLine("Сахар добавлен");
            }
            else
                Console.WriteLine("Сахар закончился!!!");
        }
        static void Espresso()
        {
            if (coffee > 0)
            {
                coffee--;
                Console.WriteLine("Ваш эспрессо готов");
            }
            else
                Console.WriteLine("Недостаточно сырья!");
            Console.WriteLine("Вам добавить сахар?(1-9 = ДА, 0 = НЕТ");
            int sugard = Convert.ToInt32(Console.ReadLine());
            if (sugard > 0)
                UsSugar();
        }

        static void Latte()
        {
            if (coffee > 0 && milk > 0)
            {
                coffee--;
                milk -= 2;
                Console.WriteLine("Ваш латте готов");
            }
            else
                Console.WriteLine("Недостаточно сырья!");
            Console.WriteLine("Вам добавить сахар?(1-9 = ДА, 0 = НЕТ");
            int sugard = Convert.ToInt32(Console.ReadLine());
            if (sugard > 0)
                UsSugar();
        }

        static void Capuchino()
        {
            if (coffee > 0 && milk > 0)
            {
                coffee--;
                milk--;
                Console.WriteLine("Ваш капучино готов");
            }
            else
                Console.WriteLine("Недостаточно сырья!");
            Console.WriteLine("Вам добавить сахар?(1-9 = ДА, 0 = НЕТ");
            int sugard = Convert.ToInt32(Console.ReadLine());
            if (sugard > 0)
                UsSugar();
        }

        static void Resurs()
        {
            Console.WriteLine("Остатки сырья:");
            Console.WriteLine($"Кофе = {coffee}");
            Console.WriteLine($"Молоко = {milk}");
            Console.WriteLine($"Сахар = {sugar}");
        }

        static void RefuelCoffeeMachine()
        {
            coffee = 10;
            milk = 5;
            sugar = 15;
            Console.WriteLine("Кофемашина заправлена!");
        }
        static void Main(string[] args)
        {
            int ch = 1;
            while (ch == 1)
            {
                Console.WriteLine("КОФЕМАШИНА");

                Console.WriteLine("Меню:");
                Console.WriteLine("1. Эспрессо");
                Console.WriteLine("2. Латте");
                Console.WriteLine("3. Капучино");
                Console.WriteLine("4. Добавить сахар(только один)");
                Console.WriteLine("5. Показать остатки сырья");
                Console.WriteLine("6. Заправить кофемашину");
                Console.WriteLine("7. Выход");

                Console.WriteLine("Введите номер кофе:");
                string num = Console.ReadLine();
                switch (num)
                {
                    case "1":
                        Espresso();
                        break;
                    case "2":
                        Latte();
                        break;
                    case "3":
                        Capuchino();
                        break;
                    case "4":
                        UsSugar();
                        break;
                    case "5":
                        Resurs();
                        break;
                    case "6":
                        RefuelCoffeeMachine();
                        break;
                    case "7":
                        ch = 0;
                        Console.WriteLine("ВЫХОД");
                        break;
                    default:
                        Console.WriteLine("Вы ввели неправильн");
                        break;

                }
            }
        }
    }
}
