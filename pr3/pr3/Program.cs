using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    // пространство имен нашей простой библиотечной системы
    namespace SimpleLibrarySystem
    {
        // класс представляет собой объект книги
        class Book
        {
            // уникальный идентификатор книги
            public int Id { get; set; }
            // название книги
            public string Title { get; set; }
            // автор книги
            public string Author { get; set; }
            // год публикации книги
            public int Year { get; set; }
            // доступность книги (если книга доступна, значит её можно выдавать)
            public bool IsAvailable { get; set; } = true;

            // переопределение метода ToString() для удобного отображения информации о книге
            public override string ToString()
            {
                return $"ID: {Id} | {Title} - {Author} ({Year}) | Статус: {(IsAvailable ? "Доступна" : "Выдана")}";
            }
        }

        // класс представляет собой объект читателя
        class Reader
        {
            // идентификатор читателя
            public int Id { get; set; }
            // имя читателя
            public string Name { get; set; }
            // электронная почта читателя
            public string Email { get; set; }
            // список идентификаторов книг, которые читатель взял на руки
            public List<int> BorrowedBooks { get; set; } = new List<int>();

            // переопределение метода ToString() для удобного отображения информации о читателе
            public override string ToString()
            {
                return $"ID: {Id} | {Name} - {Email} | Количество книг на руках: {BorrowedBooks.Count}";
            }
        }

        // основной класс приложения
        class Program
        {
            // глобальные списки книг и читателей
            static List<Book> books = new List<Book>();
            static List<Reader> readers = new List<Reader>();
            // следующие уникальные идентификаторы для новых книг и читателей
            static int nextBookId = 1;
            static int nextReaderId = 1;

            // главная точка входа в программу
            static void Main(string[] args)
            {
                // Заполняем систему начальными тестовыми данными
                AddTestData();

                // Основной цикл программы
                while (true)
                {
                    // Очищаем экран перед выводом главного меню
                    Console.Clear();

                    // Отображаем основное меню
                    Console.WriteLine("=== ИНФОРМАЦИОННАЯ СИСТЕМА БИБЛИОТЕКИ ===\n");
                    Console.WriteLine("1. Управление книгами");
                    Console.WriteLine("2. Управление читателями");
                    Console.WriteLine("3. Выдать книгу");
                    Console.WriteLine("4. Принять возврат книги");
                    Console.WriteLine("5. Просмотреть список всех книг");
                    Console.WriteLine("6. Просмотреть список всех читателей");
                    Console.WriteLine("7. Посмотреть выданные книги");
                    Console.WriteLine("0. Завершить работу\n");
                    Console.Write("Ваш выбор: ");

                    // Получаем ввод пользователя
                    string choice = Console.ReadLine();

                    // Обрабатываем выбранное действие
                    switch (choice)
                    {
                        case "1":
                            ManageBooks();
                            break;
                        case "2":
                            ManageReaders();
                            break;
                        case "3":
                            IssueBook();
                            break;
                        case "4":
                            ReturnBook();
                            break;
                        case "5":
                            ShowAllBooks();
                            break;
                        case "6":
                            ShowAllReaders();
                            break;
                        case "7":
                            ShowBorrowedBooks(); // Показать список выданных книг
                            break;
                        case "0":
                            return; // Завершаем выполнение программы
                        default:
                            Console.WriteLine("Ошибка выбора! Нажмите любую клавишу...");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            // Добавляет начальные тестовые данные
            static void AddTestData()
            {
                books.Add(new Book { Id = nextBookId++, Title = "Война и мир", Author = "Лев Толстой", Year = 1869 });
                books.Add(new Book { Id = nextBookId++, Title = "Преступление и наказание", Author = "Фёдор Достоевский", Year = 1866 });
                books.Add(new Book { Id = nextBookId++, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967 });

                readers.Add(new Reader { Id = nextReaderId++, Name = "Иван Петров", Email = "ivan@mail.ru" });
                readers.Add(new Reader { Id = nextReaderId++, Name = "Анна Иванова", Email = "anna@mail.ru" });
            }

            // Меню управления книгами
            static void ManageBooks()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== УПРАВЛЕНИЕ КНИГАМИ ===\n");
                    Console.WriteLine("1. Добавить новую книгу");
                    Console.WriteLine("2. Удалить существующую книгу");
                    Console.WriteLine("3. Поиск книги");
                    Console.WriteLine("4. Назад в главное меню\n");
                    Console.Write("Ваш выбор: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddBook(); // Создаем новую книгу
                            break;
                        case "2":
                            DeleteBook(); // Удаляем существующую книгу
                            break;
                        case "3":
                            FindBook(); // Ищем книгу по названию или автору
                            break;
                        case "4":
                            return; // Возвращаемся назад в главное меню
                    }
                }
            }

            // Метод добавления новой книги
            static void AddBook()
            {
                Console.Clear();
                Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОЙ КНИГИ ===\n");

                Console.Write("Название книги: ");
                string title = Console.ReadLine();

                Console.Write("Автор книги: ");
                string author = Console.ReadLine();

                Console.Write("Год издания: ");
                if (!int.TryParse(Console.ReadLine(), out int year))
                {
                    Console.WriteLine("Некорректный год издания! Нажмите любую клавишу...");
                    Console.ReadKey();
                    return;
                }

                // Добавляем новую книгу в библиотеку
                books.Add(new Book
                {
                    Id = nextBookId++,
                    Title = title,
                    Author = author,
                    Year = year
                });

                Console.WriteLine("\nНовая книга успешно добавлена!");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод удаления книги
            static void DeleteBook()
            {
                Console.Clear();
                Console.WriteLine("=== УДАЛЕНИЕ КНИГИ ===\n");
                ShowAllBooks(); // Сначала показываем все имеющиеся книги

                Console.Write("\nВведите ID книги для удаления: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Некорректный ID книги!");
                    Console.ReadKey();
                    return;
                }

                // Проверяем наличие книги с указанным ID
                Book book = books.FirstOrDefault(b => b.Id == id);
                if (book == null || !book.IsAvailable)
                {
                    Console.WriteLine("Данная книга либо отсутствует, либо находится на руках у читателя.");
                    Console.ReadKey();
                    return;
                }

                // Удаляем книгу из списка
                books.Remove(book);
                Console.WriteLine("Книга успешно удалена!");
                Console.ReadKey();
            }

            // Метод поиска книги
            static void FindBook()
            {
                Console.Clear();
                Console.WriteLine("=== ПОИСК КНИГ ===\n");
                Console.Write("Введите название или автора: ");
                string searchTerm = Console.ReadLine().ToLower();

                // Фильтруем книги по введенным данным
                var results = books.Where(b =>
                    b.Title.ToLower().Contains(searchTerm) ||
                    b.Author.ToLower().Contains(searchTerm)).ToList();

                Console.WriteLine($"\nКоличество результатов: {results.Count}\n");
                foreach (var result in results)
                {
                    Console.WriteLine(result); // Выводим найденные книги
                }

                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }

            // Меню управления читателями
            static void ManageReaders()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== УПРАВЛЕНИЕ ЧИТАТЕЛЯМИ ===\n");
                    Console.WriteLine("1. Зарегистрировать нового читателя");
                    Console.WriteLine("2. Удалить существующего читателя");
                    Console.WriteLine("3. Найти читателя");
                    Console.WriteLine("4. Назад в главное меню\n");
                    Console.Write("Ваш выбор: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddReader(); // Регистрация нового читателя
                            break;
                        case "2":
                            DeleteReader(); // Удаление зарегистрированного читателя
                            break;
                        case "3":
                            FindReader(); // Поиск читателя по имени или e-mail
                            break;
                        case "4":
                            return; // Возвращаемся в главное меню
                    }
                }
            }

            // Метод регистрации нового читателя
            static void AddReader()
            {
                Console.Clear();
                Console.WriteLine("=== РЕГИСТРАЦИЯ НОВОГО ЧИТАТЕЛЯ ===\n");

                Console.Write("ФИО читателя: ");
                string name = Console.ReadLine();

                Console.Write("E-mail адрес: ");
                string email = Console.ReadLine();

                // Добавляем нового читателя в базу
                readers.Add(new Reader
                {
                    Id = nextReaderId++,
                    Name = name,
                    Email = email
                });

                Console.WriteLine("\nНовый читатель успешно зарегистрирован!");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод удаления читателя
            static void DeleteReader()
            {
                Console.Clear();
                Console.WriteLine("=== УДАЛЕНИЕ ЧИТАТЕЛЯ ===\n");
                ShowAllReaders(); // Сначала показываем всех зарегистрированных пользователей

                Console.Write("\nВведите ID читателя для удаления: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Некорректный ID!");
                    Console.ReadKey();
                    return;
                }

                // Проверяем наличие читателя с таким ID
                Reader reader = readers.FirstOrDefault(r => r.Id == id);
                if (reader == null || reader.BorrowedBooks.Any())
                {
                    Console.WriteLine("Данный читатель либо отсутствует, либо имеет непогашенные долги по книгам.");
                    Console.ReadKey();
                    return;
                }

                // Удаляем читателя из базы
                readers.Remove(reader);
                Console.WriteLine("Читатель успешно удалён!");
                Console.ReadKey();
            }

            // Метод поиска читателя
            static void FindReader()
            {
                Console.Clear();
                Console.WriteLine("=== ПОИСК ЧИТАТЕЛЕЙ ===\n");
                Console.Write("Введите ФИО или E-mail: ");
                string searchTerm = Console.ReadLine().ToLower();

                // Осуществляем поиск среди читателей
                var results = readers.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.Email.ToLower().Contains(searchTerm)).ToList();

                Console.WriteLine($"\nКоличество результатов: {results.Count}\n");
                foreach (var result in results)
                {
                    Console.WriteLine(result); // Выводим найденных читателей
                }

                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод выдачи книги читателю
            static void IssueBook()
            {
                Console.Clear();
                Console.WriteLine("=== ВЫДАЧА КНИГИ ===\n");

                // Показываем доступные книги
                Console.WriteLine("Доступные книги:");
                var availableBooks = books.Where(b => b.IsAvailable).ToList();
                if (availableBooks.Count == 0)
                {
                    Console.WriteLine("Нет доступных книг для выдачи!");
                    Console.ReadKey();
                    return;
                }

                foreach (var book in availableBooks)
                {
                    Console.WriteLine(book);
                }

                Console.Write("\nВведите ID книги для выдачи: ");
                if (!int.TryParse(Console.ReadLine(), out int bookId))
                {
                    Console.WriteLine("Некорректный ID книги!");
                    Console.ReadKey();
                    return;
                }

                // Проверяем доступность выбранной книги
                Book selectedBook = books.FirstOrDefault(b => b.Id == bookId && b.IsAvailable);
                if (selectedBook == null)
                {
                    Console.WriteLine("Такая книга недоступна или выбрана неверно!");
                    Console.ReadKey();
                    return;
                }

                // Теперь выбираем читателя
                Console.WriteLine("\nСписок зарегистрированных читателей:");
                foreach (var reader in readers)
                {
                    Console.WriteLine(reader);
                }

                Console.Write("\nВведите ID читателя: ");
                if (!int.TryParse(Console.ReadLine(), out int readerId))
                {
                    Console.WriteLine("Некорректный ID читателя!");
                    Console.ReadKey();
                    return;
                }

                // Проверяем существование выбранного читателя
                Reader selectedReader = readers.FirstOrDefault(r => r.Id == readerId);
                if (selectedReader == null)
                {
                    Console.WriteLine("Такой читатель не существует!");
                    Console.ReadKey();
                    return;
                }

                // Выполняем выдачу книги
                selectedBook.IsAvailable = false;
                selectedReader.BorrowedBooks.Add(selectedBook.Id);

                Console.WriteLine($"\nКнига \"{selectedBook.Title}\" успешно выдана читателю {selectedReader.Name}.");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод приёма возврата книги
            static void ReturnBook()
            {
                Console.Clear();
                Console.WriteLine("=== ВОЗВРАТ КНИГИ ===\n");

                // Показываем выданные книги
                Console.WriteLine("Выданные книги:");
                var borrowedBooks = books.Where(b => !b.IsAvailable).ToList();
                if (borrowedBooks.Count == 0)
                {
                    Console.WriteLine("Нет выданных книг!");
                    Console.ReadKey();
                    return;
                }

                foreach (var book in borrowedBooks)
                {
                    Reader reader = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(book.Id));
                    Console.WriteLine($"{book} - принадлежит читателю: {reader?.Name}");
                }

                Console.Write("\nВведите ID книги для возврата: ");
                if (!int.TryParse(Console.ReadLine(), out int bookId))
                {
                    Console.WriteLine("Некорректный ID книги!");
                    Console.ReadKey();
                    return;
                }

                // Проверяем правильность ввода и статус книги
                Book returnedBook = books.FirstOrDefault(b => b.Id == bookId && !b.IsAvailable);
                if (returnedBook == null)
                {
                    Console.WriteLine("Такую книгу невозможно вернуть!");
                    Console.ReadKey();
                    return;
                }

                // Определяем владельца книги и выполняем возврат
                Reader borrower = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(returnedBook.Id));
                if (borrower != null)
                {
                    borrower.BorrowedBooks.Remove(returnedBook.Id);
                }

                returnedBook.IsAvailable = true;

                Console.WriteLine($"\nКнига \"{returnedBook.Title}\" успешно возвращена!");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод показывает полный список всех имеющихся книг
            static void ShowAllBooks()
            {
                Console.Clear();
                Console.WriteLine("=== СПИСОК ВСЕХ КНИГ ===\n");

                if (books.Count == 0)
                {
                    Console.WriteLine("Библиотека пуста.");
                }
                else
                {
                    foreach (var book in books)
                    {
                        Console.WriteLine(book);
                    }
                }

                Console.WriteLine($"\nОбщее количество книг: {books.Count}");
                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод выводит полный список всех зарегистрированных читателей
            static void ShowAllReaders()
            {
                Console.Clear();
                Console.WriteLine("=== СПИСОК ВСЕХ ЧИТАТЕЛЕЙ ===\n");

                if (readers.Count == 0)
                {
                    Console.WriteLine("Нет зарегистрированных читателей.");
                }
                else
                {
                    foreach (var reader in readers)
                    {
                        Console.WriteLine(reader);
                    }
                }

                Console.WriteLine($"\nОбщее количество читателей: {readers.Count}");
                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }

            // Метод выводит список выданных книг
            static void ShowBorrowedBooks()
            {
                Console.Clear();
                Console.WriteLine("=== ВЫДАННЫЕ КНИГИ ===\n");

                var borrowed = books.Where(b => !b.IsAvailable).ToList();

                if (borrowed.Count == 0)
                {
                    Console.WriteLine("Сейчас нет выданных книг.");
                }
                else
                {
                    foreach (var book in borrowed)
                    {
                        Reader reader = readers.FirstOrDefault(r => r.BorrowedBooks.Contains(book.Id));
                        Console.WriteLine($"{book} -> принадлежит читателю: {reader?.Name}");
                    }
                }

                Console.WriteLine($"\nВсего выдано книг: {borrowed.Count}");
                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }
        }
    }
}