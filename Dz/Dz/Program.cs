using System;

class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MiddleName { get; set; }

    public override string ToString()
    {
        return $"{LastName} {FirstName} {MiddleName}";
    }
}

class StudentTable
{
    private Student[] students;

    // Властивість (кількість студентів)
    public int Count
    {
        get { return students.Length; }
    }

    public StudentTable(int size)
    {
        students = new Student[size];
    }

    // Індексатор
    public Student this[int index]
    {
        get
        {
            if (index >= 0 && index < students.Length)
                return students[index];
            else
                throw new IndexOutOfRangeException();
        }
        set
        {
            if (index >= 0 && index < students.Length)
                students[index] = value;
            else
                throw new IndexOutOfRangeException();
        }
    }
}

class Program
{
    static void Main()
    {
        StudentTable table = new StudentTable(3);

        // Додавання студентів через індексатор
        table[0] = new Student { FirstName = "Іван", LastName = "Петренко", MiddleName = "Олегович" };
        table[1] = new Student { FirstName = "Олена", LastName = "Коваль", MiddleName = "Ігорівна" };
        table[2] = new Student { FirstName = "Андрій", LastName = "Шевченко", MiddleName = "Миколайович" };

        // Вивід
        Console.WriteLine("Кількість студентів: " + table.Count);

        Console.WriteLine("\nСписок студентів:");
        for (int i = 0; i < table.Count; i++)
        {
            Console.WriteLine(table[i]);
        }

        // Зміна студента
        table[1] = new Student { FirstName = "Марія", LastName = "Бондар", MiddleName = "Сергіївна" };

        Console.WriteLine("\nПісля зміни:");
        for (int i = 0; i < table.Count; i++)
        {
            Console.WriteLine(table[i]);
        }
    }
}