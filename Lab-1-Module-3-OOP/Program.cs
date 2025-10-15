using System;
using System.IO;
using System.Reflection.Emit;
using System.Text;

namespace Lab1
{
    class Student
    {
        
        public string FirstName;
        public string LastName;
        public int Course;
        public string StudentId;
        public string Hobby;
        public string IdCode;

        public Student(string firstName, string lastName, int course, string studentId, string hobby, string idCode)
        {
            FirstName = firstName;
            LastName = lastName;
            Course = course;
            StudentId = studentId;
            Hobby = hobby;
            IdCode = idCode;
        }

        public bool IsSecondCourseWithSport()
        {
            return Course == 2 && Hobby.ToLower() == "спорт";

        }

        public bool IsPlayingOnGuitar()
        {
            return Hobby.ToLower() == "гiтара";
        }

        public override string ToString()
        {
            return $"Студент {FirstName} {LastName}, Курс: {Course}, Квиток: {StudentId}, Хобі: {Hobby}, Код: {IdCode}";
        }
    }

    class Courier : Student
    {
        public Courier(string firstName, string lastName, int course, string studentId, string hobby, string idCode)
            : base(firstName, lastName, course, studentId, hobby, idCode) { }

        public void Deliver()
        {
            Console.WriteLine($"\nСтудент {FirstName} {LastName}, Курс: {Course}, Квиток: {StudentId}, Хобі: {Hobby}, Код: {IdCode} досавляє посилку");
        }
    }

    class Fireman : Student
    {
        public Fireman(string firstName, string lastName, int course, string studentId, string hobby, string idCode)
            : base(firstName, lastName, course, studentId, hobby, idCode) { }

        public void Extinguish()
        {
            Console.WriteLine($"Студент {FirstName} {LastName}, Курс: {Course}, Квиток: {StudentId}, Хобі: {Hobby}, Код: {IdCode} гасить пожежу.");
        }
    }

    class Sportsman : Student
    {
        public Sportsman(string firstName, string lastName, int course, string studentId, string hobby, string idCode)
            : base(firstName, lastName, course, studentId, hobby, idCode) { }

        public void Healthy()
        {
            Console.WriteLine($"Студент {FirstName} {LastName}, Курс: {Course}, Квиток: {StudentId}, Хобі: {Hobby}, Код: {IdCode}");
        }
    }

    class FileWorker
    {
        private string fileName;

        public FileWorker(string fileName)
        {
            this.fileName = fileName;
        }

        public void SaveStudents(Student[] students, int count)
        {
            using (StreamWriter streamWriter = new StreamWriter(fileName))
            {
                for (int i = 0; i < count; i++)
                {
                    streamWriter.WriteLine("Студент " + students[i].FirstName + " " + students[i].LastName);
                    streamWriter.WriteLine("{");
                    streamWriter.WriteLine($"\"firstname\": \"{students[i].FirstName}\",");
                    streamWriter.WriteLine($"\"lastname\": \"{students[i].LastName}\",");
                    streamWriter.WriteLine($"\"course\": \"{students[i].Course}\",");
                    streamWriter.WriteLine($"\"studentId\": \"{students[i].StudentId}\",");
                    streamWriter.WriteLine($"\"hobby\": \"{students[i].Hobby}\",");
                    streamWriter.WriteLine($"\"idcode\": \"{students[i].IdCode}\"");
                    streamWriter.WriteLine("};");
                }
            }
        }

        public Student[] LoadStudents(int max)
        {
            Student[] result = new Student[max];
            int count = 0;

            using (StreamReader streamReader = new StreamReader(fileName))
            {
                string line;
                while ((line = streamReader.ReadLine()) != null)
                {
                    if (line.StartsWith("Студент"))
                    {
                        string firstName, lastName, studentId, hobby, idCode;
                        int course;

                        streamReader.ReadLine();
                        firstName = streamReader.ReadLine().Split('"')[3];
                        lastName = streamReader.ReadLine().Split('"')[3];
                        course = int.Parse(streamReader.ReadLine().Split('"')[3]);
                        studentId = streamReader.ReadLine().Split('"')[3];
                        hobby = streamReader.ReadLine().Split('"')[3];
                        idCode = streamReader.ReadLine().Split('"')[3];
                        streamReader.ReadLine();

                        result[count++] = new Student(firstName, lastName, course, studentId, hobby, idCode);
                    }
                }
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Скільки студентів ввести? ");
            int amount = int.Parse(Console.ReadLine());

            Student[] students = new Student[20];
            for (int i = 0; i < amount; i++)
            {
                Console.WriteLine($"\nВведіть дані студента {i + 1}:");
                Console.Write("Ім'я: ");
                string fn = Console.ReadLine();
                Console.Write("Прізвище: ");
                string ln = Console.ReadLine();
                Console.Write("Курс: ");
                int course = int.Parse(Console.ReadLine());
                Console.Write("Студентський квиток: ");
                string stId = Console.ReadLine();
                Console.Write("Хобі: ");
                string hobby = Console.ReadLine();
                Console.Write("Ідентифікаційний код: ");
                string idc = Console.ReadLine();

                students[i] = new Student(fn, ln, course, stId, hobby, idc);
            }


            FileWorker fileWorker = new FileWorker("students.txt");
            fileWorker.SaveStudents(students, amount);

            Student[] loaded = fileWorker.LoadStudents(20);

            Console.WriteLine("\nУсі студенти з файлу (Ім'я, Прізвище, Курс, Студентський квиток, Хоббі, Ідентифікаційний код):");
            for (int i = 0; i < loaded.Length && loaded[i] != null; i++)
                Console.WriteLine(loaded[i]);

            Console.WriteLine("\nСтуденти, які грають на гітарі:");
            for (int i = 0; i < loaded.Length && loaded[i] != null; i++)
                if (loaded[i].IsPlayingOnGuitar())
                {
                    Console.WriteLine(loaded[i]);
                }

            Console.WriteLine("\nСтуденти 2-го курсу зі спортом:");
            for (int i = 0; i < loaded.Length && loaded[i] != null; i++)
                if (loaded[i].IsSecondCourseWithSport())
                {
                    Console.WriteLine(loaded[i]);                   
                }

            Sportsman sportsman = new Sportsman("Емануель", "Спартак", 2, "54333", "Спорт", "389746291");
            sportsman.Healthy();

            Courier courier = new Courier("Андрій", "Кур'єр", 3, "89643", "Кур'єрство", "379104902");
            courier.Deliver();

            Fireman fireman = new Fireman("Петро", "Пожежник", 2, "90498", "Вогонь", "948692085");
            fireman.Extinguish();
        }
    }
}
