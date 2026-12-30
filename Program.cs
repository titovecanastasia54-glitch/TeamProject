using System;

namespace TeamProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Сравнение двух объектов Edition с одинаковыми данными");
            Edition edition1 = new Edition("Наука и жизнь", new DateTime(2025, 12, 1), 5000);
            Edition edition2 = new Edition("Наука и жизнь", new DateTime(2025, 12, 1), 5000);
            Console.WriteLine("Первый объект: " + edition1.ToString());
            Console.WriteLine("Второй объект: " + edition2.ToString());
            Console.WriteLine("Ссылки равны (ReferenceEquals): " + ReferenceEquals(edition1, edition2));
            Console.WriteLine("Объекты равны (Equals): " + edition1.Equals(edition2));
            Console.WriteLine("Объекты равны (операция ==): " + (edition1 == edition2));
            Console.WriteLine("Объекты не равны (операция !=): " + (edition1 != edition2));
            Console.WriteLine("Хэш-код первого объекта: " + edition1.GetHashCode());
            Console.WriteLine("Хэш-код второго объекта: " + edition2.GetHashCode());

            Console.WriteLine("\n2. Попытка задать отрицательный тираж");
            try
            {
                edition1.Circulation = -100;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine("\n3. Журнал со статьями и редакторами");
            Magazine magazine = new Magazine("Наука и жизнь", Frequency.Monthly, new DateTime(2025, 12, 1), 5000);
            Person editor1 = new Person("Петр", "Петров", new DateTime(1985, 3, 10));
            Person editor2 = new Person("Анна", "Сидорова", new DateTime(1990, 5, 20));
            Person editor3 = new Person("Иван", "Иванов", new DateTime(1975, 7, 15));
            magazine.AddEditors(editor1, editor2, editor3);
            magazine.AddArticles(
                new Article(new Person("Петр", "Петров", new DateTime(1985, 3, 10)), "Космос", 8.5),
                new Article(new Person("Анна", "Сидорова", new DateTime(1990, 5, 20)), "Генетика", 9.0),
                new Article(new Person("Мария", "Кузнецова", new DateTime(1980, 10, 10)), "Наука и жизнь", 7.5),
                new Article(new Person("Олег", "Смирнов", new DateTime(1992, 2, 2)), "История космоса", 6.0)
            );
            Console.WriteLine(magazine.ToString());
            Console.WriteLine("\nКраткая информация:");
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\n4. Свойство Edition журнала");
            Console.WriteLine(magazine.Edition.ToString());

            Console.WriteLine("\n5. Полная копия журнала");
            Magazine copy = (Magazine)magazine.DeepCopy();
            magazine.Name = "Измененный журнал";
            magazine.Circulation = 100;
            ((Article)magazine.Articles[0]).Title = "Измененная статья";
            ((Article)magazine.Articles[0]).Rating = 1.0;
            ((Person)magazine.Editors[0]).Name = "Измененный редактор";
            Console.WriteLine("Копия:");
            Console.WriteLine(copy.ToString());
            Console.WriteLine("\nИсходный журнал после изменений:");
            Console.WriteLine(magazine.ToString());

            Console.WriteLine("\n6. Статьи с рейтингом больше 7");
            foreach (Article article in copy.GetArticlesWithRating(7))
            {
                Console.WriteLine(article.ToString());
            }

            Console.WriteLine("\n7. Статьи, в названии которых есть \"осмос\"");
            foreach (Article article in copy.GetArticlesWithString("осмос"))
            {
                Console.WriteLine(article.ToString());
            }

            Console.WriteLine("\nДополнительное задание");
            Console.WriteLine("\n8. Статьи, авторы которых не являются редакторами журнала");
            foreach (Article article in copy)
            {
                Console.WriteLine(article.ToString());
            }

            Console.WriteLine("\n9. Статьи, авторы которых являются редакторами журнала");
            foreach (Article article in copy.GetArticlesByEditors())
            {
                Console.WriteLine(article.ToString());
            }

            Console.WriteLine("\n10. Редакторы, у которых нет статей в журнале");
            foreach (Person editor in copy.GetEditorsWithoutArticles())
            {
                Console.WriteLine(editor.ToString());
            }
        }
    }
}
