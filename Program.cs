PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

void PrintHeader() {
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("0_0");
    Console.WriteLine("Дата формирования отчёта: 25.11.2026");
}
void PrintFooter() {
    Console.WriteLine(">_<");
    Console.WriteLine("   Конец программы");
    Console.WriteLine("X_X");
}

void PrintStudentCard(string name, int age)
{
    Console.WriteLine($" Студент: {name}, возраст: {age}");
}
PrintStudentCard("Егор", 18);
PrintStudentCard("Валерия", 17);