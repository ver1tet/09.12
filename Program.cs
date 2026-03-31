using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CourseworkApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // ЗАПУСК ПЕРВОГО ЗАДАНИЯ
            RunDictionaryApp();

            // ЗАПУСК ВТОРОГО ЗАДАНИЯ (раскомментируй строку ниже и раскомментируй классы в конце файла)
            // QuizApp.Run();
        }

        #region Завдання 1: Словники (Повний код)

        static void RunDictionaryApp()
        {
            DictionaryManager manager = new DictionaryManager();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ДОДАТОК «СЛОВНИКИ» ===");
                Console.WriteLine("1. Створити словник");
                Console.WriteLine("2. Додати слово та переклад");
                Console.WriteLine("3. Замінити слово або переклад");
                Console.WriteLine("4. Видалити слово або переклад");
                Console.WriteLine("5. Шукати переклад");
                Console.WriteLine("6. Експортувати результат");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": manager.CreateDictionary(); break;
                    case "2": manager.AddEntry(); break;
                    case "3": manager.EditEntry(); break;
                    case "4": manager.DeleteEntry(); break;
                    case "5": manager.SearchWord(); break;
                    case "6": manager.ExportWord(); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
        }

        class DictionaryData
        {
            public string Type { get; set; }
            public Dictionary<string, List<string>> Words { get; set; } = new Dictionary<string, List<string>>();
        }

        class DictionaryManager
        {
            private string CurrentFile => "dictionary.json";
            private DictionaryData _data = new DictionaryData();

            public DictionaryManager()
            {
                if (File.Exists(CurrentFile))
                {
                    string json = File.ReadAllText(CurrentFile);
                    _data = JsonSerializer.Deserialize<DictionaryData>(json) ?? new DictionaryData();
                }
            }

            private void Save()
            {
                File.WriteAllText(CurrentFile, JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true }));
            }

            public void CreateDictionary()
            {
                Console.Clear();
                Console.Write("Введіть тип словника (напр. Англо-український): ");
                _data.Type = Console.ReadLine();
                _data.Words.Clear();
                Save();
                Console.WriteLine("Словник створено!");
                Console.ReadKey();
            }

            public void AddEntry()
            {
                Console.Clear();
                Console.Write("Введіть слово: ");
                string word = Console.ReadLine().ToLower().Trim();
                Console.Write("Введіть переклади (через кому): ");
                List<string> translations = Console.ReadLine().Split(',').Select(t => t.Trim().ToLower()).ToList();

                if (_data.Words.ContainsKey(word))
                {
                    _data.Words[word].AddRange(translations);
                    _data.Words[word] = _data.Words[word].Distinct().ToList(); // Прибираємо дублікати
                }
                else
                {
                    _data.Words[word] = translations;
                }
                Save();
                Console.WriteLine("Успішно додано!");
                Console.ReadKey();
            }

            public void EditEntry()
            {
                Console.Clear();
                Console.Write("Яке слово хочете змінити? ");
                string word = Console.ReadLine().ToLower().Trim();

                if (!_data.Words.ContainsKey(word))
                {
                    Console.WriteLine("Слово не знайдено.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("1. Змінити саме слово\n2. Змінити варіант перекладу");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Введіть нове слово: ");
                    string newWord = Console.ReadLine().ToLower().Trim();
                    var translations = _data.Words[word];
                    _data.Words.Remove(word);
                    _data.Words[newWord] = translations;
                    Console.WriteLine("Слово змінено!");
                }
                else if (choice == "2")
                {
                    var translations = _data.Words[word];
                    for (int i = 0; i < translations.Count; i++)
                        Console.WriteLine($"{i + 1}. {translations[i]}");

                    Console.Write("Оберіть номер перекладу для зміни: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= translations.Count)
                    {
                        Console.Write("Введіть новий переклад: ");
                        translations[index - 1] = Console.ReadLine().ToLower().Trim();
                        Console.WriteLine("Переклад змінено!");
                    }
                }
                Save();
                Console.ReadKey();
            }

            public void DeleteEntry()
            {
                Console.Clear();
                Console.Write("Введіть слово для видалення: ");
                string word = Console.ReadLine().ToLower().Trim();

                if (!_data.Words.ContainsKey(word))
                {
                    Console.WriteLine("Слово не знайдено.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("1. Видалити слово ПОВНІСТЮ\n2. Видалити один варіант перекладу");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    _data.Words.Remove(word);
                    Console.WriteLine("Слово повністю видалено.");
                }
                else if (choice == "2")
                {
                    var translations = _data.Words[word];
                    if (translations.Count <= 1)
                    {
                        Console.WriteLine("Неможливо видалити останній варіант перекладу. Видаліть слово повністю.");
                    }
                    else
                    {
                        for (int i = 0; i < translations.Count; i++)
                            Console.WriteLine($"{i + 1}. {translations[i]}");

                        Console.Write("Оберіть номер перекладу для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= translations.Count)
                        {
                            translations.RemoveAt(index - 1);
                            Console.WriteLine("Переклад видалено.");
                        }
                    }
                }
                Save();
                Console.ReadKey();
            }

            public void SearchWord()
            {
                Console.Clear();
                Console.Write("Введіть слово для пошуку: ");
                string word = Console.ReadLine().ToLower().Trim();

                if (_data.Words.TryGetValue(word, out var translations))
                {
                    Console.WriteLine($"Переклади ({_data.Type}):");
                    foreach (var t in translations) Console.WriteLine($"- {t}");
                }
                else
                {
                    Console.WriteLine("Слово не знайдено.");
                }
                Console.ReadKey();
            }

            public void ExportWord()
            {
                Console.Clear();
                Console.Write("Введіть слово для експорту: ");
                string word = Console.ReadLine().ToLower().Trim();

                if (_data.Words.TryGetValue(word, out var translations))
                {
                    string exportText = $"Слово: {word}\nТип словника: {_data.Type}\nПереклади:\n" + string.Join("\n", translations);
                    File.WriteAllText($"{word}_export.txt", exportText);
                    Console.WriteLine($"Експортовано у файл {word}_export.txt");
                }
                else
                {
                    Console.WriteLine("Слово не знайдено.");
                }
                Console.ReadKey();
            }
        }
        #endregion

        /* ==============================================================================
           ЗАВДАННЯ 2: ВІКТОРИНА (Повністю готовий код, розкоментуй для використання)
           ==============================================================================

        #region Завдання 2: Вікторина

        public class User
        {
            public string Login { get; set; }
            public string Password { get; set; }
            public DateTime BirthDate { get; set; }
            public Dictionary<string, int> PastResults { get; set; } = new Dictionary<string, int>(); // Категорія -> Рахунок
        }

        public class Question
        {
            public string Text { get; set; }
            public List<string> Options { get; set; } = new List<string>();
            public List<int> CorrectIndices { get; set; } = new List<int>(); // Індекси правильних відповідей (від 0)
        }

        public class QuizCategory
        {
            public string Name { get; set; }
            public List<Question> Questions { get; set; } = new List<Question>();
        }

        public static class QuizApp
        {
            static List<User> Users = new List<User>();
            static List<QuizCategory> Quizzes = new List<QuizCategory>();
            static User CurrentUser = null;
            static string UsersFile = "users.json";
            static string QuizzesFile = "quizzes.json";

            public static void Run()
            {
                LoadData();
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== ВІКТОРИНА ===");
                    Console.WriteLine("1. Вхід");
                    Console.WriteLine("2. Реєстрація");
                    Console.WriteLine("3. Редактор вікторин (Утиліта)");
                    Console.WriteLine("0. Вихід");
                    Console.Write("\nВибір: ");

                    string choice = Console.ReadLine();
                    if (choice == "0") break;
                    if (choice == "1") Login();
                    if (choice == "2") Register();
                    if (choice == "3") EditorLogin();
                }
            }

            static void LoadData()
            {
                if (File.Exists(UsersFile)) Users = JsonSerializer.Deserialize<List<User>>(File.ReadAllText(UsersFile));
                if (File.Exists(QuizzesFile)) Quizzes = JsonSerializer.Deserialize<List<QuizCategory>>(File.ReadAllText(QuizzesFile));
            }

            static void SaveData()
            {
                File.WriteAllText(UsersFile, JsonSerializer.Serialize(Users, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(QuizzesFile, JsonSerializer.Serialize(Quizzes, new JsonSerializerOptions { WriteIndented = true }));
            }

            static void Register()
            {
                Console.Clear();
                Console.Write("Новий логін: ");
                string login = Console.ReadLine();
                if (Users.Any(u => u.Login == login)) { Console.WriteLine("Логін зайнятий!"); Console.ReadKey(); return; }
                
                Console.Write("Пароль: ");
                string pass = Console.ReadLine();
                Console.Write("Дата народження (РРРР-ММ-ДД): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime bd)) { Console.WriteLine("Невірний формат."); Console.ReadKey(); return; }

                Users.Add(new User { Login = login, Password = pass, BirthDate = bd });
                SaveData();
                Console.WriteLine("Реєстрація успішна!");
                Console.ReadKey();
            }

            static void Login()
            {
                Console.Clear();
                Console.Write("Логін: ");
                string login = Console.ReadLine();
                Console.Write("Пароль: ");
                string pass = Console.ReadLine();

                CurrentUser = Users.FirstOrDefault(u => u.Login == login && u.Password == pass);
                if (CurrentUser == null) { Console.WriteLine("Помилка входу."); Console.ReadKey(); return; }

                UserMenu();
            }

            static void UserMenu()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine($"Привіт, {CurrentUser.Login}!");
                    Console.WriteLine("1. Стартувати вікторину");
                    Console.WriteLine("2. Мої минулі результати");
                    Console.WriteLine("3. Топ-20");
                    Console.WriteLine("4. Налаштування профілю");
                    Console.WriteLine("0. Вихід");
                    string choice = Console.ReadLine();

                    if (choice == "0") break;
                    if (choice == "1") StartQuiz();
                    if (choice == "2") ShowMyResults();
                    if (choice == "3") ShowTop20();
                    if (choice == "4") Settings();
                }
            }

            static void StartQuiz()
            {
                Console.Clear();
                if (Quizzes.Count == 0) { Console.WriteLine("Немає доступних вікторин."); Console.ReadKey(); return; }

                Console.WriteLine("Оберіть розділ:");
                for (int i = 0; i < Quizzes.Count; i++) Console.WriteLine($"{i + 1}. {Quizzes[i].Name}");
                Console.WriteLine($"{Quizzes.Count + 1}. Змішана вікторина");

                int.TryParse(Console.ReadLine(), out int choice);
                List<Question> selectedQuestions = new List<Question>();
                string categoryName = "Змішана";

                if (choice > 0 && choice <= Quizzes.Count)
                {
                    categoryName = Quizzes[choice - 1].Name;
                    selectedQuestions = Quizzes[choice - 1].Questions.OrderBy(x => Guid.NewGuid()).Take(20).ToList();
                }
                else if (choice == Quizzes.Count + 1)
                {
                    selectedQuestions = Quizzes.SelectMany(q => q.Questions).OrderBy(x => Guid.NewGuid()).Take(20).ToList();
                }
                else return;

                int score = 0;
                foreach (var q in selectedQuestions)
                {
                    Console.Clear();
                    Console.WriteLine(q.Text);
                    for (int i = 0; i < q.Options.Count; i++) Console.WriteLine($"{i + 1}. {q.Options[i]}");
                    
                    Console.Write("Ваші відповіді (через кому, напр. 1,3): ");
                    var userAnswers = Console.ReadLine().Split(',').Select(x => int.Parse(x.Trim()) - 1).OrderBy(x => x).ToList();
                    var correctAnswers = q.CorrectIndices.OrderBy(x => x).ToList();

                    if (userAnswers.SequenceEqual(correctAnswers)) score++;
                }

                Console.Clear();
                Console.WriteLine($"Вікторина завершена! Правильних відповідей: {score} / {selectedQuestions.Count}");
                CurrentUser.PastResults[categoryName + " " + DateTime.Now.ToString("g")] = score;
                SaveData();
                Console.ReadKey();
            }

            static void ShowMyResults()
            {
                Console.Clear();
                Console.WriteLine("=== Ваші результати ===");
                foreach (var res in CurrentUser.PastResults) Console.WriteLine($"{res.Key}: {res.Value} балів");
                Console.ReadKey();
            }

            static void ShowTop20()
            {
                // Спрощена логіка Топ-20
                Console.Clear();
                var allResults = Users.SelectMany(u => u.PastResults.Select(r => new { u.Login, r.Value }))
                                      .OrderByDescending(x => x.Value).Take(20);
                
                Console.WriteLine("=== ТОП 20 ГРАВЦІВ ===");
                int i = 1;
                foreach (var res in allResults) Console.WriteLine($"{i++}. {res.Login} - {res.Value} балів");
                Console.ReadKey();
            }

            static void Settings()
            {
                Console.Clear();
                Console.Write("Новий пароль: ");
                CurrentUser.Password = Console.ReadLine();
                Console.Write("Нова дата народження (РРРР-ММ-ДД): ");
                if (DateTime.TryParse(Console.ReadLine(), out DateTime bd)) CurrentUser.BirthDate = bd;
                SaveData();
                Console.WriteLine("Оновлено!");
                Console.ReadKey();
            }

            // --- УТИЛІТА РЕДАКТОРА ---
            static void EditorLogin()
            {
                Console.Clear();
                Console.Write("Логін адміна (введіть admin): ");
                if (Console.ReadLine() != "admin") return;
                Console.Write("Пароль адміна (введіть admin): ");
                if (Console.ReadLine() != "admin") return;

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== РЕДАКТОР ВІКТОРИН ===");
                    Console.WriteLine("1. Створити категорію");
                    Console.WriteLine("2. Додати питання в категорію");
                    Console.WriteLine("0. Вихід");
                    string choice = Console.ReadLine();

                    if (choice == "0") break;
                    if (choice == "1")
                    {
                        Console.Write("Назва категорії: ");
                        Quizzes.Add(new QuizCategory { Name = Console.ReadLine() });
                        SaveData();
                    }
                    if (choice == "2")
                    {
                        if (Quizzes.Count == 0) continue;
                        Console.WriteLine("Оберіть категорію (індекс):");
                        for (int i = 0; i < Quizzes.Count; i++) Console.WriteLine($"{i}. {Quizzes[i].Name}");
                        int catIdx = int.Parse(Console.ReadLine());

                        var q = new Question();
                        Console.Write("Текст питання: ");
                        q.Text = Console.ReadLine();
                        
                        Console.Write("Варіанти відповідей (через крапку з комою ';'): ");
                        q.Options = Console.ReadLine().Split(';').Select(x => x.Trim()).ToList();

                        Console.Write("Індекси ПРАВИЛЬНИХ відповідей (від 1, через кому): ");
                        q.CorrectIndices = Console.ReadLine().Split(',').Select(x => int.Parse(x.Trim()) - 1).ToList();

                        Quizzes[catIdx].Questions.Add(q);
                        SaveData();
                    }
                }
            }
        }
        #endregion
        */
    }
}