using System;
using FileStorageLib;

namespace Lab31_Variant7
{
    public class EntityRepository
    {
        private readonly FileService _fileService;
        private Person[] _items;

        public EntityRepository(FileService fileService)
        {
            _fileService = fileService;
            _items = new Person[0];
        }

        public Person[] GetAll() => _items;

        public void Add(Person person)
        {
            Person[] next = new Person[_items.Length + 1];
            for (int i = 0; i < _items.Length; i++)
                next[i] = _items[i];
            next[_items.Length] = person;
            _items = next;
        }

        public bool RemoveById(string id)
        {
            int index = -1;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].GetUniqueId().Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }
            if (index == -1) return false;

            Person[] next = new Person[_items.Length - 1];
            int pos = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (i != index)
                {
                    next[pos++] = _items[i];
                }
            }
            _items = next;
            return true;
        }

        public Person[] FindByLastNameOrId(string query)
        {
            int count = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].LastName.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                    _items[i].GetUniqueId().Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            Person[] found = new Person[count];
            int pos = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].LastName.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                    _items[i].GetUniqueId().Equals(query, StringComparison.OrdinalIgnoreCase))
                {
                    found[pos++] = _items[i];
                }
            }
            return found;
        }

        public Student[] GetStudentsWithIdealWeight()
        {
            int count = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] is Student st && st.HasIdealWeight())
                    count++;
            }

            Student[] result = new Student[count];
            int pos = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] is Student st && st.HasIdealWeight())
                    result[pos++] = st;
            }
            return result;
        }

        public void SaveToFile()
        {
            string[] blocks = new string[_items.Length];
            for (int i = 0; i < _items.Length; i++)
            {
                blocks[i] = _items[i].ToFileBlock();
            }
            _fileService.WriteAllLines(blocks);
        }

        public void LoadFromFile()
        {
            string[] lines = _fileService.ReadAllLines();
            _items = new Person[0];
            if (lines.Length == 0) return;

            string currentType = "";
            string firstName = "", lastName = "", id = "", passport = "";
            int height = 0;
            double weight = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("Student ")) currentType = "Student";
                else if (line.StartsWith("Librarian ")) currentType = "Librarian";
                else if (line.StartsWith("SoftwareDeveloper ")) currentType = "SoftwareDeveloper";
                else if (line.Contains("\"firstname\"")) firstName = ExtractValue(line);
                else if (line.Contains("\"lastname\"")) lastName = ExtractValue(line);
                else if (line.Contains("\"height\"")) int.TryParse(ExtractValue(line), out height);
                else if (line.Contains("\"weight\"")) double.TryParse(ExtractValue(line), out weight);
                else if (line.Contains("\"studentId\"") || line.Contains("\"libraryCard\"") || line.Contains("\"employeeId\""))
                    id = ExtractValue(line);
                else if (line.Contains("\"passport\"")) passport = ExtractValue(line);
                else if (line.EndsWith("};"))
                {
                    if (currentType == "Student")
                        Add(new Student(firstName, lastName, height, weight, id, passport));
                    else if (currentType == "Librarian")
                        Add(new Librarian(firstName, lastName, id));
                    else if (currentType == "SoftwareDeveloper")
                        Add(new SoftwareDeveloper(firstName, lastName, id));
                }
            }
        }

        private string ExtractValue(string line)
        {
            int colon = line.IndexOf(':');
            if (colon == -1) return "";
            string part = line.Substring(colon + 1).Trim().TrimEnd(',', ';', '}');
            return part.Trim('"');
        }
    }
}