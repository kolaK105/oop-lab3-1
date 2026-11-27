using System;
using System.Text;
using FileStorageLib;

namespace Lab31_Variant7
{
    public class ConsoleMenu
    {
        private readonly EntityRepository _repo;

        public ConsoleMenu(EntityRepository repo)
        {
            _repo = repo;
        }

        public void Run()
        {
            SeedDefaultData();
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ (Варіант 7) ---");
                Console.WriteLine("1. Показати всі записи");
                Console.WriteLine("2. Додати студента");
                Console.WriteLine("3. Додати бібліотекаря або розробника");
                Console.WriteLine("4. Пошук за прізвищем або ID");
                Console.WriteLine("5. Видалити запис за ID");
                Console.WriteLine("6. Студенти з ідеальною вагою (Ріст - 110 = Вага)");
                Console.WriteLine("7. Зберегти у файл");
                Console.WriteLine("8. Завантажити з файлу");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": ShowAll(); break;
                    case "2": AddStudent(); break;
                    case "3": AddOther(); break;
                    case "4": Search(); break;
                    case "5": Remove(); break;
                    case "6": ShowIdealWeightStudents(); break;
                    case "7": _repo.SaveToFile(); Console.WriteLine("Дані збережено."); break;
                    case "8": _repo.LoadFromFile(); Console.WriteLine("Дані завантажено."); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт меню."); break;
                }
            }
        }

        private void SeedDefaultData()
        {
            _repo.Add(new Student("Іван", "Коваленко", 180, 70, "KB123456", "AA112233"));
            _repo.Add(new Student("Олена", "Мельник", 168, 58, "KB654321", "BB445566"));
            _repo.Add(new Student("Тарас", "Бондар", 175, 72, "KB111222", "CC778899"));
            _repo.Add(new Student("Марія", "Ткаченко", 165, 55, "KB333444", "123456789"));
            _repo.Add(new Librarian("Ганна", "Савченко", "LIB01"));
            _repo.Add(new SoftwareDeveloper("Андрій", "Шевчук", "DEV07"));
        }

        private void ShowAll()
        {
            Person[] all = _repo.GetAll();
            for (int i = 0; i < all.Length; i++)
            {
                string extra = all[i] is IBicycleRider rider ? $" | {rider.RideBicycle()}" : "";
                Console.WriteLine($"[{all[i].GetEntityType()}] {all[i].LastName} {all[i].FirstName} (ID: {all[i].GetUniqueId()}) - {all[i].DoWork()}{extra}");
            }
        }

        private void AddStudent()
        {
            Console.Write("Ім'я: ");
            string fn = Console.ReadLine() ?? "";
            Console.Write("Прізвище: ");
            string ln = Console.ReadLine() ?? "";
            Console.Write("Ріст (см): ");
            int.TryParse(Console.ReadLine(), out int h);
            Console.Write("Вага (кг): ");
            double.TryParse(Console.ReadLine(), out double w);
            Console.Write("Студентський квиток (напр. KB123456): ");
            string sid = Console.ReadLine() ?? "";
            Console.Write("Паспорт (напр. AA123456 або 9 цифр): ");
            string pass = Console.ReadLine() ?? "";

            if (!DataValidator.IsValidName(fn) || !DataValidator.IsValidName(ln) ||
                !DataValidator.IsValidStudentId(sid) || !DataValidator.IsValidPassport(pass) || h <= 0 || w <= 0)
            {
                Console.WriteLine("Помилка валідації введених даних.");
                return;
            }
            _repo.Add(new Student(fn, ln, h, w, sid, pass));
            Console.WriteLine("Студента додано.");
        }

        private void AddOther()
        {
            Console.Write("Тип (1 - Бібліотекар, 2 - Розробник): ");
            string type = Console.ReadLine() ?? "";
            Console.Write("Ім'я: ");
            string fn = Console.ReadLine() ?? "";
            Console.Write("Прізвище: ");
            string ln = Console.ReadLine() ?? "";
            Console.Write("Код (напр. LIB02 або DEV09): ");
            string code = Console.ReadLine() ?? "";

            if (!DataValidator.IsValidName(fn) || !DataValidator.IsValidName(ln) || !DataValidator.IsValidCode(code))
            {
                Console.WriteLine("Помилка валідації даних.");
                return;
            }
            if (type == "1") _repo.Add(new Librarian(fn, ln, code));
            else if (type == "2") _repo.Add(new SoftwareDeveloper(fn, ln, code));
            else { Console.WriteLine("Невідомий тип."); return; }
            Console.WriteLine("Запис додано.");
        }

        private void Search()
        {
            Console.Write("Введіть прізвище або ID: ");
            string q = Console.ReadLine() ?? "";
            Person[] found = _repo.FindByLastNameOrId(q);
            Console.WriteLine($"Знайдено записів: {found.Length}");
            for (int i = 0; i < found.Length; i++)
                Console.WriteLine($"{found[i].GetEntityType()}: {found[i].LastName} {found[i].FirstName}, ID={found[i].GetUniqueId()}");
        }

        private void Remove()
        {
            Console.Write("Введіть ID для видалення: ");
            string id = Console.ReadLine() ?? "";
            Console.WriteLine(_repo.RemoveById(id) ? "Видалено." : "Запис не знайдено.");
        }

        private void ShowIdealWeightStudents()
        {
            _repo.LoadFromFile();
            Student[] ideal = _repo.GetStudentsWithIdealWeight();
            Console.WriteLine($"Кількість студентів з ідеальною вагою (з файлу): {ideal.Length}");
            for (int i = 0; i < ideal.Length; i++)
                Console.WriteLine($"{ideal[i].LastName} {ideal[i].FirstName}, Ріст: {ideal[i].Height}, Вага: {ideal[i].Weight}, Квиток: {ideal[i].StudentId}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            FileService fileService = new FileService("database.txt");
            EntityRepository repo = new EntityRepository(fileService);
            ConsoleMenu menu = new ConsoleMenu(repo);
            menu.Run();
        }
    }
}