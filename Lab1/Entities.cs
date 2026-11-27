using System;

namespace Lab31_Variant7
{
    public interface IBicycleRider
    {
        string RideBicycle();
    }

    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        protected Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public abstract string DoWork();
        public abstract string GetUniqueId();
        public abstract string GetEntityType();
        public abstract string ToFileBlock();
    }

    public class Student : Person, IBicycleRider
    {
        public int Height { get; set; }
        public double Weight { get; set; }
        public string StudentId { get; set; }
        public string Passport { get; set; }

        public Student(string firstName, string lastName, int height, double weight, string studentId, string passport)
            : base(firstName, lastName)
        {
            Height = height;
            Weight = weight;
            StudentId = studentId;
            Passport = passport;
        }

        public bool HasIdealWeight()
        {
            return Math.Abs((Height - 110) - Weight) < 0.01;
        }

        public override string DoWork() => "Навчається в університеті";
        public string RideBicycle() => $"{FirstName} {LastName} їде на велосипеді";
        public override string GetUniqueId() => StudentId;
        public override string GetEntityType() => "Student";

        public override string ToFileBlock()
        {
            return $"Student {FirstName}{LastName}\n" +
                   $"{{\n  \"firstname\": \"{FirstName}\",\n" +
                   $"  \"lastname\": \"{LastName}\",\n" +
                   $"  \"height\": \"{Height}\",\n" +
                   $"  \"weight\": \"{Weight}\",\n" +
                   $"  \"studentId\": \"{StudentId}\",\n" +
                   $"  \"passport\": \"{Passport}\"\n}};";
        }
    }

    public class Librarian : Person
    {
        public string LibraryCard { get; set; }

        public Librarian(string firstName, string lastName, string libraryCard)
            : base(firstName, lastName)
        {
            LibraryCard = libraryCard;
        }

        public override string DoWork() => "Видає книги у бібліотеці";
        public override string GetUniqueId() => LibraryCard;
        public override string GetEntityType() => "Librarian";

        public override string ToFileBlock()
        {
            return $"Librarian {FirstName}{LastName}\n" +
                   $"{{\n  \"firstname\": \"{FirstName}\",\n" +
                   $"  \"lastname\": \"{LastName}\",\n" +
                   $"  \"libraryCard\": \"{LibraryCard}\"\n}};";
        }
    }

    public class SoftwareDeveloper : Person, IBicycleRider
    {
        public string EmployeeId { get; set; }

        public SoftwareDeveloper(string firstName, string lastName, string employeeId)
            : base(firstName, lastName)
        {
            EmployeeId = employeeId;
        }

        public override string DoWork() => "Розробляє програмне забезпечення";
        public string RideBicycle() => $"{FirstName} {LastName} катається на велосипеді після роботи";
        public override string GetUniqueId() => EmployeeId;
        public override string GetEntityType() => "SoftwareDeveloper";

        public override string ToFileBlock()
        {
            return $"SoftwareDeveloper {FirstName}{LastName}\n" +
                   $"{{\n  \"firstname\": \"{FirstName}\",\n" +
                   $"  \"lastname\": \"{LastName}\",\n" +
                   $"  \"employeeId\": \"{EmployeeId}\"\n}};";
        }
    }
}