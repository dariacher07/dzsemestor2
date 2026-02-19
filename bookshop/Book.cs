namespace bookshop
{
        public class Book
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public Author? Author { get; set; }
            public Genre? Genre { get; set; } 
            public bool Sale { get; set; } 

            public Book(int id, string name, Author author, Genre genre, bool sale)
            {
                Id = id;
                Name = name;
                Author = author;
                Genre = genre;
                Sale = sale;
            }
        }
    }
