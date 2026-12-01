// using System.ComponentModel;
// using System.Runtime.CompilerServices;

// PrintHeader();
// PrintHeader();
// Console.WriteLine("Основная часть программы");
// PrintFooter();

// void PrintHeader() {
//     Console.WriteLine("^_^");
//     Console.WriteLine("Лабораторная работа №13");
//     Console.WriteLine("0_0");
//     Console.WriteLine("Дата формирования отчёта: 25.11.2026");
// }
// void PrintFooter() {
//     Console.WriteLine(">_<");
//     Console.WriteLine("   Конец программы");
//     Console.WriteLine("X_X");
// }

// void PrintStudentCard(string name, int age, string group)
// {
//     Console.WriteLine($" Студент: {name}, возраст: {age}, группа: {group}");
// }
// PrintStudentCard("Егор", 18, "ИСП-252");
// PrintStudentCard("Валерия", 17, "ИСП-254");

// double CalculateScholarship(double baseAmount, double bonusPercent)
// {
//     return baseAmount + baseAmount * bonusPercent / 100;
// }
// bool IsEligibleForBonus(double averageGrade)
// {
//     return averageGrade >= 4.5;
// }
// double baseScholarship = 2000;
// double studentAverageGrade = 4.8;
// if (IsEligibleForBonus(studentAverageGrade))
// {
//     double resultWithBonus = CalculateScholarship(baseScholarship, 15);
//     Console.WriteLine($"Студент с баллом {studentAverageGrade} получает надбавку. Стипендия {resultWithBonus}");
// }
// else
// {
//     double resultWithoutBonus = CalculateScholarship(baseScholarship, 0);
//     Console.WriteLine($"Студент с баллом {studentAverageGrade} без надбавки. Стипендия {resultWithoutBonus}");
// }

// double CalculateAverageGrade(int[] grades)
// {
//     int sum = 0;
//     foreach (int grade in grades)
//     {
//         sum += grade;
//     }
//     return (double)sum / grades.Length;
// }
// int CountFives(int[] grades)
// {
//     int count = 0;
//     foreach (int grade in grades)
//     {
//         if (grade == 5)
//         {
//             count++;
//         }
//     }
//     return count;
// }
// int[] grades = { 4, 5, 3, 5, 4 };
// double average = CalculateAverageGrade(grades);
// int fivesCount = CountFives(grades);
// Console.WriteLine($"Средний балл: {average}. Количество пятерок: {fivesCount}");

// class Program
// {
//     static void Main()
//     {
//         Console.WriteLine(Add(2, 3));
//         Console.WriteLine(Add(2.5, 3.5));
//         Console.WriteLine(Add(2, 3, 4));
//     }
//     static int Add(int a, int b)
//     {
//         return a + b;
//     }
//     static double Add(double a, double b)
//     {
//         return a + b;
//     }
//     static int Add(int a, int b, int c)
//     {
//         return a + b + c;
//     }
// }
//Задача Г

int[] testNumbers = { 4, 12, 7, 9, 3, 15, 8 };
int maxNumber = FindMax(testNumbers);
Console.WriteLine($"Максимальное число в массиве: {maxNumber}");
int FindMax(int[] numbers)
{
    if (numbers == null || numbers.Length == 0)
    {
        Console.WriteLine($"Массив пуст");
        return 0;
    }
    int max = numbers[0];
    foreach (int num in numbers)
    {
        if (num > max)
        {
            max = num;
        }
    }
    return max;
}
//Задача Б
 static void PrintPerson(string name, int age)
{
    Console.WriteLine($"Имя {name}, возраст {age}");
}
 static void Main()
{
    PrintPerson("Иван, 19");
    PrintPerson("Мария, 20");
    PrintPerson("Алексей, 22");
}


// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname))
// {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

//Вариант 1
static void PrintSeparator()
{
    Console.WriteLine("-----");
}

//Вариант 6
static int CountVowels(string word)
{
    int count = 0;
    string vowels = "aeiouyауоиеёэюяы";
    string lowerWord = word.ToLower();
    foreach (char c in lowerWord)
    {
        if (vowels.Contains(c))
        {
            count++;
        }
    }
    return count;
}
static void Main()
{
    //для варианта 1 первый вывод
    Console.WriteLine("Вывод 1");
    PrintSeparator();
    Console.WriteLine("Вывод 2");
    PrintSeparator();
    Console.WriteLine("Вывод 3");
    PrintSeparator();

    Console.WriteLine("Считаем гласные");
    string word1 = "Программирование";
    string word2 = "Алгоритмизация";
    int vowels1 = CountVowels(word1);
    int vowels2 = CountVowels(word2);
    Console.WriteLine($"В слове '{word1}' гласных {vowels1} ");
    Console.WriteLine($"В слове '{word2}' гласных {vowels2} ");
}
