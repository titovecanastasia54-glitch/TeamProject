using System;

namespace TeamProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Magazine magazine = new Magazine();
            Console.WriteLine("Журнал по умолчанию (краткая информация):");
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\nИндексатор:");
            Console.WriteLine("Weekly: " + magazine[Frequency.Weekly]);
            Console.WriteLine("Monthly: " + magazine[Frequency.Monthly]);
            Console.WriteLine("Yearly: " + magazine[Frequency.Yearly]);

            magazine.Name = "Наука и жизнь";
            magazine.Frequency = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2025, 12, 1);
            magazine.Circulation = 5000;
            magazine.Articles = new Article[]
            {
                new Article(new Person("Петр", "Петров", new DateTime(1985, 3, 10)), "Космос", 8.5)
            };
            Console.WriteLine("\nЖурнал после изменения свойств (полная информация):");
            Console.WriteLine(magazine.ToString());

            magazine.AddArticles(
                new Article(new Person("Анна", "Сидорова", new DateTime(1990, 5, 20)), "Генетика", 9.0),
                new Article(new Person("Мария", "Кузнецова", new DateTime(1980, 10, 10)), "Наука и жизнь", 7.5)
            );
            Console.WriteLine("\nЖурнал после добавления статей:");
            Console.WriteLine(magazine.ToString());

            Console.WriteLine("\nВведите число строк и число столбцов через пробел, запятую или точку с запятой:");
            string input = Console.ReadLine();
            string[] parts = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);

            Article[] oneArray = new Article[nrow * ncolumn];
            Article[,] twoArray = new Article[nrow, ncolumn];
            Article[][] jaggedArray = new Article[nrow][];

            for (int i = 0; i < oneArray.Length; i++)
            {
                oneArray[i] = new Article();
            }
            for (int i = 0; i < nrow; i++)
            {
                jaggedArray[i] = new Article[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    twoArray[i, j] = new Article();
                    jaggedArray[i][j] = new Article();
                }
            }

            int start = Environment.TickCount;
            for (int i = 0; i < oneArray.Length; i++)
            {
                oneArray[i].Rating = 5.0;
            }
            int timeOne = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    twoArray[i, j].Rating = 5.0;
                }
            }
            int timeTwo = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    jaggedArray[i][j].Rating = 5.0;
                }
            }
            int timeJagged = Environment.TickCount - start;

            Console.WriteLine("\nЧисло строк: " + nrow + ", число столбцов: " + ncolumn);
            Console.WriteLine("Одномерный массив: " + timeOne + " мс");
            Console.WriteLine("Двумерный прямоугольный массив: " + timeTwo + " мс");
            Console.WriteLine("Двумерный ступенчатый массив: " + timeJagged + " мс");
        }
    }
}
