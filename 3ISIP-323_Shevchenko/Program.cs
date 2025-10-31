using System;
using System.Collections.Generic;
using System.Linq;

List<Person> people = new List<Person>();
List<Teacher> prepods = new List<Teacher>();
List<Student> students = new List<Student>();
Dictionary<Course, List<Student>> cour_stud = new Dictionary<Course, List<Student>>();

void add_Teacher(List<Teacher> prepods, List<Person> people)
{
    Console.WriteLine("Введите имя преподавателя: ");
    string name = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(name)) { Console.WriteLine("Имя не может быть пустым!"); return; }

    Console.WriteLine("Введите возраст: ");
    if (!int.TryParse(Console.ReadLine(), out int age))
    {
        Console.WriteLine("Возраст должен быть числом!");
        return;
    }

    Console.WriteLine("Введите опыт работы (в годах): ");
    if (!int.TryParse(Console.ReadLine(), out int exp))
    {
        Console.WriteLine("Опыт должен быть числом!");
        return;
    }

    Teacher newPrepod = new Teacher(name, age, exp);
    prepods.Add(newPrepod);
    people.Add(newPrepod);

    Console.WriteLine("Преподаватель успешно добавлен!\n");
}

void add_Student(List<Student> students, List<Person> people)
{
    Console.WriteLine("Введите имя студента: ");
    string name = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(name)) { Console.WriteLine("Имя не может быть пустым!"); return; }

    Console.WriteLine("Введите курс (номер): ");
    if (!int.TryParse(Console.ReadLine(), out int course))
    {
        Console.WriteLine("Номер курса должен быть числом!");
        return;
    }

    Console.WriteLine("Введите возраст: ");
    if (!int.TryParse(Console.ReadLine(), out int age))
    {
        Console.WriteLine("Возраст должен быть числом!");
        return;
    }

    Student newStudent = new Student(name, age, course);
    students.Add(newStudent);
    people.Add(newStudent);

    Console.WriteLine("Студент успешно добавлен!\n");
}

void sign_up(List<Student> students, Dictionary<Course, List<Student>> cour_stud)
{
    if (students.Count == 0)
    {
        Console.WriteLine("Сначала добавьте студентов!");
        return;
    }

    if (cour_stud.Count == 0)
    {
        Console.WriteLine("Сначала добавьте курсы!");
        return;
    }

    Console.Write("Введите ID студента: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID должен быть числом!");
        return;
    }

    Student temp = students.FirstOrDefault(s => s.ID == id);
    if (temp == null)
    {
        Console.WriteLine("Студент не найден!");
        return;
    }

    Console.Write("Введите название курса: ");
    string courseName = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(courseName))
    {
        Console.WriteLine("Название курса не может быть пустым!");
        return;
    }

    foreach (var key in cour_stud.Keys)
    {
        if (key.NameCourse.Equals(courseName, StringComparison.OrdinalIgnoreCase))
        {
            if (!cour_stud[key].Contains(temp))
            {
                cour_stud[key].Add(temp);
                Console.WriteLine("Студент успешно записан на курс!");
            }
            else
            {
                Console.WriteLine("Этот студент уже записан на данный курс!");
            }
            return;
        }
    }

    Console.WriteLine("Курс не найден!");
}

void add_course(List<Teacher> prepods)
{
    if (prepods.Count == 0)
    {
        Console.WriteLine("Сначала добавьте преподавателя!");
        return;
    }

    Console.WriteLine("Введите название курса: ");
    string name = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("Название курса не может быть пустым!");
        return;
    }

    Console.WriteLine("Введите время проведения: ");
    string time = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(time))
    {
        Console.WriteLine("Время не может быть пустым!");
        return;
    }

    Console.WriteLine("Введите ID преподавателя: ");
    if (!int.TryParse(Console.ReadLine(), out int ID))
    {
        Console.WriteLine("ID должен быть числом!");
        return;
    }

    Teacher foundPrepod = prepods.FirstOrDefault(p => p.ID == ID);
    if (foundPrepod == null)
    {
        Console.WriteLine("Преподаватель не найден!");
        return;
    }

    Course newCourse = new Course(name, time, foundPrepod);
    cour_stud.Add(newCourse, new List<Student>());
    Console.WriteLine("Курс успешно добавлен!\n");
}

void print_students(List<Student> students)
{
    if (students.Count == 0)
    {
        Console.WriteLine("Студентов пока нет!");
        return;
    }

    Console.WriteLine("Список студентов:\n");
    foreach (var s in students)
        s.Print();
}

void print_teachers(List<Teacher> prepods)
{
    if (prepods.Count == 0)
    {
        Console.WriteLine("Преподавателей пока нет!");
        return;
    }

    Console.WriteLine("Список преподавателей:\n");
    foreach (var t in prepods)
        t.Print();
}

void print_courses(Dictionary<Course, List<Student>> cour_stud)
{
    if (cour_stud.Count == 0)
    {
        Console.WriteLine("Курсов пока нет!");
        return;
    }

    foreach (var pair in cour_stud)
    {
        Console.WriteLine($"Курс: {pair.Key.NameCourse}");
        Console.WriteLine($"Преподаватель: {pair.Key.GetTeacherName()}");
        Console.WriteLine("Студенты:");
        if (pair.Value.Count == 0)
            Console.WriteLine("  Пока никто не записан.");
        else
            foreach (var s in pair.Value)
                Console.WriteLine($"  {s.ID}: {s.FIO}");
        Console.WriteLine();
    }
}

// ---------- Главное меню ----------
while (true)
{
    Console.WriteLine("\n-------------------- МЕНЮ ------------------");
    Console.WriteLine("1 - Работа со студентами");
    Console.WriteLine("2 - Работа с преподавателями");
    Console.WriteLine("3 - Работа с курсами");
    Console.WriteLine("0 - Выход");
    Console.WriteLine("-------------------------------------------");
    Console.Write("Выберите пункт: ");
    string choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            while (true)
            {
                Console.WriteLine("\n------ МЕНЮ СТУДЕНТОВ ------");
                Console.WriteLine("1 - Добавить студента");
                Console.WriteLine("2 - Записать студента на курс");
                Console.WriteLine("3 - Вывести всех студентов");
                Console.WriteLine("0 - Назад");
                Console.Write("Выберите пункт: ");
                string c = Console.ReadLine()?.Trim();

                if (c == "0") break;
                else if (c == "1") add_Student(students, people);
                else if (c == "2") sign_up(students, cour_stud);
                else if (c == "3") print_students(students);
                else Console.WriteLine("Такой команды нет!");
            }
            break;

        case "2":
            while (true)
            {
                Console.WriteLine("\n------ МЕНЮ ПРЕПОДАВАТЕЛЕЙ ------");
                Console.WriteLine("1 - Добавить преподавателя");
                Console.WriteLine("2 - Показать всех преподавателей");
                Console.WriteLine("0 - Назад");
                Console.Write("Выберите пункт: ");
                string c = Console.ReadLine()?.Trim();

                if (c == "0") break;
                else if (c == "1") add_Teacher(prepods, people);
                else if (c == "2") print_teachers(prepods);
                else Console.WriteLine("Такой команды нет!");
            }
            break;

        case "3":
            while (true)
            {
                Console.WriteLine("\n------ МЕНЮ КУРСОВ ------");
                Console.WriteLine("1 - Добавить курс");
                Console.WriteLine("2 - Показать курсы и студентов");
                Console.WriteLine("0 - Назад");
                Console.Write("Выберите пункт: ");
                string c = Console.ReadLine()?.Trim();

                if (c == "0") break;
                else if (c == "1") add_course(prepods);
                else if (c == "2") print_courses(cour_stud);
                else Console.WriteLine("Такой команды нет!");
            }
            break;

        case "0":
            Console.WriteLine("Завершение программы...");
            return;

        default:
            Console.WriteLine("Такой команды нет, попробуйте ещё раз!");
            break;
    }
}

// ---------- Классы ----------
class Person
{
    public string FIO { get; private set; }
    private int Age;
    private static int ids = 0;
    public int ID { get; private set; }

    public Person(string fio, int age)
    {
        ids++;
        ID = ids;
        FIO = fio;
        Age = age;
    }

    public virtual void Print()
    {
        Console.WriteLine($"ID: {ID}, ФИО: {FIO}, Возраст: {Age}");
    }
}

class Student : Person
{
    private int CourseNumber { get; set; }

    public Student(string fio, int age, int courseNumber) : base(fio, age)
    {
        CourseNumber = courseNumber;
    }

    public override void Print()
    {
        Console.WriteLine("Студент:");
        base.Print();
        Console.WriteLine($"Курс обучения: {CourseNumber}\n");
    }
}

class Teacher : Person
{
    public int Exp { get; private set; }

    public Teacher(string fio, int age, int exp) : base(fio, age)
    {
        Exp = exp;
    }

    public override void Print()
    {
        Console.WriteLine("Преподаватель:");
        base.Print();
        Console.WriteLine($"Опыт работы: {Exp} лет\n");
    }
}

class Course
{
    public string NameCourse { get; private set; }
    private string Time { get; set; }
    private Teacher Teacher { get; set; }

    public Course(string name_cour, string time, Teacher teacher)
    {
        NameCourse = name_cour;
        Time = time;
        Teacher = teacher;
    }

    public string GetTeacherName() => Teacher.FIO;
}

