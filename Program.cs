using System;
using LINQpractic;
using System.Linq;
using System.Text;

namespace LINQpractic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[] numbers = { 3, 8, 15, 22, 7, 49, 64, 10, 21, 35, 56, 80 };

            //  весь массив целых
            Console.WriteLine("=== Задание 1 (Массив целых чисел) ===\n");
            var numberAll = 
                from n in numbers
                select n;
            Console.WriteLine($"Исходный массив: {string.Join(", ", numberAll)}");

            // Четные числа
            var numberEven =
                from n in numbers
                where n % 2 == 0
                select n;
            Console.WriteLine($"Четные числа: {string.Join(", ", numberEven)}");

            // НЕЧетные числа
            var numbersOdds =
                from n in numbers
                where n % 2 != 0
                select n;
            Console.WriteLine($"НЕчетные числа: {string.Join(", ", numbersOdds)}");

            //Отримати значення більше заданого
            int treshold = 20;
            var numberTresh =
                from n in numbers
                where n > treshold
                select n;
            Console.WriteLine($"Больше {treshold}: {string.Join(", ", numberTresh)}");

            //Отримати числа в заданому діапазоні;
            int minRange = 10;
            int maxRange = 50;
            var rangeNum =
                (from n in numbers
                 where n >= minRange && n <= maxRange
                 select n).ToList();

            Console.WriteLine($"В диапазоне  [{minRange}, {maxRange}]: {string.Join(", ", rangeNum)}");

            //Отримати числа кратні семи. Результат відсортувати за зростанням
            var numberSeven =
                (from n in numbers
                 where n % 7 == 0
                 orderby n ascending
                 select n).ToList();
            Console.WriteLine($"Кратные 7(по возрастанию): {string.Join(", ", numberSeven)}");

            //Отримати числа кратні восьми. Результат відсортувати за спаданням.
            var numberOcto =
                (from n in numbers
                 where n % 8 == 0
                 orderby n descending
                 select n).ToList();
            Console.WriteLine($"Кратные 8(по убыванию): {string.Join(", ", numberOcto)}");
            Console.WriteLine(new string('-', 50));

            //=========================================
            Console.WriteLine("\n=== Задание 2 (Массив названий городов) ===\n");
            string[] citis = { "Amsterdam", "Newark", "Nairobi", "Rome", "Berlin", "Neapolis", "Madrid", "Nice", "Oslo", "Monaco" };
            
            //Получить весь массив городов;
            var AllCitis = (from c in citis select c).ToList();
            Console.WriteLine($"Исходный массив: {string.Join(", ", AllCitis)}");

            //Получить города с длиной названия, равной заданному;
            int targetLength = 6;
            var citisLength = 
                from c in citis
                where c.Length == targetLength
                select c;
            Console.WriteLine($"Города длиной {targetLength} символов: {string.Join(", ", citisLength)}");

            //Получить города, названия которых начинаются с буквы A;
            var citisLetersA = (from c in citis
                                where c.StartsWith("A")
                                select c).ToList();
            Console.WriteLine($"Начинаются на \"А\": {string.Join(", ", citisLetersA)}");

            //Получить города, названия которых оканчиваются буквой M;
            var citisLetersM = (from c in citis
                                where c.EndsWith("m")
                                select c).ToList();
            Console.WriteLine($"Оканчиваются на \"m\": {string.Join(", ", citisLetersM)}");

            //Получить города, названия которых начинаются с буквы N и заканчиваются буквой K;
            var startNendK = (from c in citis
                                where c.StartsWith("N") && c.EndsWith("k")
                                select c).ToList();
            Console.WriteLine($"Начинаются на \"N\", Оканчиваются на \"k\": {string.Join(", ", startNendK)}");

            //Получить города названия которых начинаются на Ne.Результат отсортировать по убыванию.
            var startNe = (from c in citis
                              where c.StartsWith("Ne")
                              orderby c descending
                              select c).ToList();
            Console.WriteLine($"Начинаются на \"Ne\" (по убыванию): {string.Join(", ", startNe)}");
            Console.WriteLine(new string('-', 50));
            //===============================================

            Console.WriteLine("=== Задание 3 (массив студентов) ===\n");
            Student[] students = new Student[] 
            {
                new Student("Boris", "Johnson", 20, "MIT"),
                new Student("Anna", "Brown", 19, "Oxford"),
                new Student("Boris", "Petrov", 22, "Cambridge"),
                new Student("Chris", "Brock", 21, "MIT"),
                new Student("Grace", "Lee", 25, "MIT"),
                new Student("Henry", "Oxfordson", 17, "Oxford"),
                new Student("Frank", "Bronson", 23, "Stanford"),
                new Student("Elena", "Brooks", 24, "Oxford"),
                new Student("David", "Smith", 18, "Harvard") 
            };

            //Получить весь массив студентов
            var AllStudent =
                (from s in students
                 select s).ToList();
            Console.Write($"Весь список: \n{string.Join(" ", AllStudent)}\n");

            //Получить студентов с именем Boris;
            var nameBoris =
                (from s in students
                 where s.FirstName == "Boris"
                 select s).ToList();
            Console.WriteLine($"\nСтуденты с именем \"Boris\": {string.Join(" ", nameBoris)}\n");

            //Получить студентов с фамилией, которая начинается с Bro;
            var nameBro =
                from s in students
                where s.LastName.StartsWith("Bro")
                select s;
            Console.WriteLine($"Студенты с фамилией на \"Bro\": {string.Join(" ", nameBro)}\n");

            //Получить студентов старше 19 лет;
            var studentAge19 =
                from s in students
                where s.Age > 19
                select s;
            Console.WriteLine($"Студенты старше 19: {string.Join(" ", studentAge19)}\n");

            //Получить студентов старше 20 лет и младше 23 лет;
            var student19Age23 = 
                (from s in students
                 where s.Age >20 && s.Age <23
                 select s).ToList();
            Console.WriteLine($"Студенты старше 20 и меньше 23: {string.Join(" ", student19Age23)}\n");

            //Получить студентов, обучающихся в MIT;
            var studentMIT =
                (from s in students
                 where s.Universytet == "MIT"
                 select s).ToList();
            Console.WriteLine($"Студенты, обучающихся в MIT: {string.Join(" ", studentMIT)}\n");

            //Получить студентов, обучающихся в Oxford и их возраст старше 18 лет.
            //Результат отсортировать по убыванию.
            var studentOxford =
                (from s in students
                 where s.Age > 18 && s.Universytet == "Oxford"
                 orderby s.Age descending
                 select s).ToList();
            Console.WriteLine($"Студенты, обучающихся в Oxford: {string.Join(" ", studentOxford)}\n");
            Console.WriteLine(new string('-', 50));
            //===============================================

            Console.WriteLine("=== Задание 4 (пользовательская сортировка) ===\n");
            string[] words = { "cat", "elephant", "dog", "hippopotamus", "ant", "kangaroo", "fox" };

            var wordsAll =
                (from w in words
                 select w).ToList();
            Console.WriteLine($"Исходный массив: [ {string.Join(", ", wordsAll)} ]");

            //Сортировка по количеству символов(по возрастанию)
            var countCharword =
                (from w in words
                 orderby w.Length ascending
                 select w).ToList();
            Console.WriteLine($"Сортировка по количеству символов(по возрастанию: [ {string.Join(", ", countCharword)} ]");

            //Сортировка по количеству символов(по убыванию)
            var charLength =
                (from w in words
                 orderby w.Length descending
                 select w).ToList();
            Console.WriteLine($"Сортировка по количеству символов(по убыванию): [ {string.Join(", ", charLength)} ]");

            //строки длиной ровно 3 символа
            var length3char =
                (from w in words
                 where w.Length == 3
                 orderby w.Length descending
                 select w).ToList();
            Console.WriteLine($"Сортировка строки длиной 3 символа: [ {string.Join(", ", length3char)} ]");
            Console.WriteLine(new string('-', 50));
        }
    }
}
