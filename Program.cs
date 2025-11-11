using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @static
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////1
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //bool Honest = honest(num1);
            //Console.WriteLine(Honest);

            ////2
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //int answer = factorial(num2);
            //Console.WriteLine(answer);

            //// Задание 3
            //string str = Console.ReadLine();
            //int answer = CountStr(str);
            //Console.WriteLine(answer);

            //// Задание 4
            //string str = Console.ReadLine();
            //bool answer = ans(str);
            //Console.WriteLine(answer);

            ////Задание 6
            //int num = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(simple(num));

            //Задание 10
            double num = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(norm(num));

        }




        // Задание 1
        //Проверка чётности числа: Напишите функцию, которая принимает целое число и возвращает true, если число четное, и false в противном случае.
        static bool honest(int num1)
        {
            bool honest = false;
            if (num1 % 2 == 0)
            {
                honest = true;
            }
            return honest;
        }

        // Задание 2
        //Вычисление факториала числа: Напишите функцию, которая принимает целое число и возвращает его факториал (произведение всех чисел от 1 до этого числа).
        static int factorial(int num2)
        {
            int factorial = 1;
            for (int i = 2; i <= num2; i++)
            {
                factorial *= i;
            }
            return factorial;
        }

        // Задание 3
        //Подсчет гласных: Напишите функцию, которая принимает строку в качестве аргумента и возвращает количество гласных букв в этой строке (a, e, i, o, u, y). Регистр не должен иметь значения.
        static int CountStr(string str)
        {
            int countStr = 0;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == 'a' || str[i] == 'e' || str[i] == 'i' || str[i] == 'o' || str[i] == 'u' || str[i] == 'y')
                {
                    countStr++;
                }
            }
            return countStr;
        }

        //Задание 4
        //Проверка на палиндром: Напишите функцию, которая принимает строку и возвращает true, если строка является палиндромом (читается одинаково в обоих направлениях), и false в противном случае. Пробелы и знаки препинания игнорируются. Регистр не должен иметь значения.
        static bool ans(string str)
        {
            bool answer = false;
            string reverse = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                reverse += str[i];
            }
            if (reverse == str)
            {
                answer = true;
            }
            return answer;
        }

        //Задание 6
        // Проверка на простое число: Напишите функцию, которая принимает целое число и возвращает true, если число является простым, и false в противном случае.
        static bool simple(int num)
        {
            bool answer = false;
            int count = 0;
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    count++;
                }
            }
            if (count == 0)
            {
                answer = true;
            }
            return answer;
        }

        //Задание 10
        //
        static string norm(double num)
        {
            long num1 = (long)num;
            string strNum = Convert.ToString(num1);
            for (long i = 0; i < num1; i++)
            {
                if (i % 3 == 0)
                {

                }
            }
        }
    }
}
