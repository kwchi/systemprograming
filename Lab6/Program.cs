namespace Lab6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string targetPath = @"C:\Users\Lenovo\OneDrive\Документи\КНУ\4 курс\2 семестр\системне програмування";

            Console.WriteLine($"Робоча директорія: {targetPath}");

            if (!Directory.Exists(targetPath))
            {
                Console.WriteLine("Помилка: Вказаного каталогу не існує. Перевірте правильність шляху.");
                return;
            }

            Console.WriteLine("\n=== ЗАВДАННЯ 1: Ієрархія каталогів та файлів ===");
            DirectoryInfo dirInfo = new DirectoryInfo(targetPath);
            Console.WriteLine($"Структура для: {dirInfo.FullName}");
            PrintHierarchy(dirInfo, "");

            Console.WriteLine("\n=== ЗАВДАННЯ 2: Пошук файлу ===");
            Console.WriteLine("Введіть ім'я файлу для пошуку (наприклад, Program.cs):");
            string searchPattern = Console.ReadLine();
            
            SearchFiles(targetPath, searchPattern);

            Console.WriteLine("\nНатисніть Enter для завершення...");
            Console.ReadLine();
        }

        // Рекурсивний метод для Завдання 1
        static void PrintHierarchy(DirectoryInfo dir, string indent)
        {
            try
            {
                Console.WriteLine($"{indent}📁 [Папка] {dir.Name}");

                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    Console.WriteLine($"{indent}  📄 [Файл] {file.Name} ({file.Length} байт)");
                }

                DirectoryInfo[] subDirs = dir.GetDirectories();
                foreach (DirectoryInfo subDir in subDirs)
                {
                    PrintHierarchy(subDir, indent + "  ");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"{indent}  🚫 [Відмовлено в доступі до {dir.Name}]");
            }
        }

        // Метод для Завдання 2
        static void SearchFiles(string path, string searchPattern)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                
                FileInfo[] foundFiles = dir.GetFiles(searchPattern, SearchOption.AllDirectories);

                if (foundFiles.Length == 0)
                {
                    Console.WriteLine("Файлів не знайдено.");
                }
                else
                {
                    Console.WriteLine($"\nЗнайдено файлів: {foundFiles.Length}");
                    Console.WriteLine(new string('-', 30));

                    foreach (FileInfo f in foundFiles)
                    {
                        Console.WriteLine($"Ім'я файлу:   {f.Name}");
                        Console.WriteLine($"Повний шлях:  {f.FullName}");
                        Console.WriteLine($"Розмір:       {f.Length} байт");
                        Console.WriteLine($"Час створення:{f.CreationTime}");
                        Console.WriteLine($"Атрибути:     {f.Attributes}");
                        Console.WriteLine(new string('-', 30));
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка пошуку: Немає доступу до деяких системних підкаталогів. Спробуйте вказати більш конкретну папку для пошуку.");
            }
        }
    }
}