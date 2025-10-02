using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "PR-10";
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            do
            {
                int m = 3;
                int[,] a = new int[m, m];
                Random rnd = new Random();
                Console.WriteLine("Исходный");
                //генерация и вывод исходного массива
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < m; j++)
                        a[i, j] = rnd.Next(-10, 10);
                }

                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < m; j++)
                        Console.Write(a[i, j] + " ");
                    Console.WriteLine();
                }
                Console.WriteLine("Задача:");
                //вывод последнего элемента
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(a[m - 1, m - 1] + " ");
                Console.ResetColor();
                //вывод массива
                for (int i = 1; i < m; i++) Console.Write(a[0, i] + " "); Console.WriteLine();
                for (int i = 0; i < m; i++) Console.Write(a[1, i] + " "); Console.WriteLine();
                for (int i = 0; i < m - 1; i++) Console.Write(a[2, i] + " ");
                //вывод первого элемента
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(a[0, 0]);
                Console.ResetColor();

                string work;
                do
                {
                    Console.Write("+/-: ");
                    work = Convert.ToString(Console.ReadLine());
                    if (work != "+" && work != "-")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Повторите ввод!");
                        Console.ResetColor();
                    }
                }
                while (work != "+" && work != "-");
                if (work == "-") break;
            } while (true);
            Console.ReadKey();
        }
    }
}