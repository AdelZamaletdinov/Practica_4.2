using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_4._2
{
    internal class Program
    {
        static bool CheckLenght(string password)
        {
            int counter = 0;
            foreach (char symbol in password)
            {
                if (symbol != ' ')
                    counter++;
            }
            if (counter >= 8)
            {
                return true;
            }

            else
            {
                return false;
            }
        }

        static bool CheckDigit(string password)
        {
            int counter = 0;
            foreach (char symbol in password)
            {
                if (char.IsDigit(symbol))
                    counter++;
            }
            if (counter >= 1)
                return true;
            else
                return false;
        }

        static bool CheckUpper(string password)
        {
            int counter = 0;
            foreach (char symbol in password)
            {
                if (char.IsUpper(symbol))
                    counter++;
            }
            if (counter >= 1)
                return true;
            else
                return false;
        }

        static bool Result(string password)
        {
            return CheckLenght(password) && CheckDigit(password) && CheckUpper(password);
        }

        static void Report(string password)
        {
            if (CheckLenght(password))
                Console.WriteLine("Длмна не меньше 8 символов ");
            else
                Console.WriteLine("Длина меньше 8 символов!!!");

            if (CheckDigit(password))
                Console.WriteLine("Пароль содержит цифру");
            else
                Console.WriteLine("Пароль не содержит цифры!!!");

            if (CheckUpper(password))
                Console.WriteLine("Пароль содержит заглавную букву");
            else
                Console.WriteLine("Пароль не содержит заглавную букву!!!");

            if (Result(password))
                Console.WriteLine("Пароль надежный");
            else
                Console.WriteLine("Пароль не надежный!!!");
        }

        static void Main(string[] args)
        {
            string password = Console.ReadLine();
            Report(password);
        }
    }
}
