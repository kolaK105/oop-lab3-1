using System;
using System.IO;
using System.Text;

namespace FileStorageLib
{
    public class FileService
    {
        private readonly string _filePath;

        public FileService(string filePath)
        {
            _filePath = filePath;
        }

        public void WriteAllLines(string[] lines)
        {
            using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    writer.WriteLine(lines[i]);
                }
            }
        }

        public string[] ReadAllLines()
        {
            if (!File.Exists(_filePath))
                return new string[0];

            int count = 0;
            using (FileStream fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                while (reader.ReadLine() != null)
                {
                    count++;
                }
            }

            string[] result = new string[count];
            using (FileStream fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                for (int i = 0; i < count; i++)
                {
                    result[i] = reader.ReadLine() ?? string.Empty;
                }
            }
            return result;
        }
    }
}