namespace bookshop
{
    public class DataFromFile
    {
        public static List<Author> LoadAuthors(string filePath)
        {
            var authors = new List<Author>();

            if (!File.Exists(filePath))
            {
                return authors;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string[] parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        if (int.TryParse(parts[0], out int id))
                        {
                            string name = parts[1];
                            authors.Add(new Author(id, name));
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка нет id");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"ошибка строка должна быть из id,Name");
                    }
                }
            }
            return authors;
        }
        public static List<Genre> LoadGenres(string filePath)
        {
            var genres = new List<Genre>();

            if (!File.Exists(filePath))
            {
                return genres;
            }

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        if (int.TryParse(parts[0], out int id))
                        {
                            string name = parts[1];
                            genres.Add(new Genre(id, name));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка при чтении файла жанров: {ex.Message}");
            }
            return genres;
        }
        public static List<Book> LoadBooks(string path, List<Author> authors, List<Genre> genres)
        {
            var books = new List<Book>();
            if (!File.Exists(path))
            {
                return books;
            }
            try
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length >= 5)
                    {
                        if (int.TryParse(parts[0], out int bookId) && int.TryParse(parts[2], out int authorId) &&
                            int.TryParse(parts[3], out int genreId) && bool.TryParse(parts[4], out bool sale))
                        {
                            string name = parts[1];
                            Author author = null;
                            foreach (var currentAuthor in authors)
                            {
                                if (currentAuthor.Id == authorId)
                                {
                                    author = currentAuthor;
                                    break;
                                }
                            }
                            Genre genre = null;
                            foreach (var currentGenre in genres)
                            {
                                if (currentGenre.Id == genreId)
                                {
                                    genre = currentGenre;
                                    break;
                                }
                            }
                            if (author != null && genre != null)
                            {
                                books.Add(new Book(bookId, name, author, genre, sale));
                            }
                            else
                            {
                                Console.WriteLine($"для книги не найден автор или жанр.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка данных");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка при чтении файла книг: {ex.Message}");
            }
            return books;
        }
        public static void SaveAuthors(string filePath, List<Author> authors)
        {
            var lines = new List<string>();
            foreach (var author in authors)
            {
                lines.Add($"{author.Id};{author.Name}");
            }
            File.WriteAllLines(filePath, lines);
        }
        public static void SaveGenres(string filePath, List<Genre> genres)
        {
            var lines = new List<string>();
            foreach (var genre in genres)
            {
                lines.Add($"{genre.Id};{genre.Name}");
            }
            File.WriteAllLines(filePath, lines);
        }
        public static void SaveBooks(string filePath, List<Book> books)
        {
            var lines = new List<string>();
            foreach (var book in books)
            {
                int authorId;
                if (book.Author != null)
                {
                    authorId = book.Author.Id;
                }
                else
                {
                    authorId = 0;
                }

                int genreId;
                if (book.Genre != null)
                {
                    genreId = book.Genre.Id;
                }
                else
                {
                    genreId = 0;
                }
                lines.Add($"{book.Id};{book.Name};{authorId};{genreId};{book.Sale}");
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}




