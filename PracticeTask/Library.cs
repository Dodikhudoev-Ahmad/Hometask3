using System;

namespace PracticeTask
{
    public class Library
    {
        List<Book> books = new List<Book>();
        
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void RemoveBook(string bookTitle)
        {
            var a = books.Find(a => a.bookTitle == bookTitle);
            books.Remove(a);
        }

        public void SearchBookByAuthor(string author)
        {
            var b = books.Find(b => b.author == author);
            if (b != null)
                Console.WriteLine(b.ToString());
            else
                Console.WriteLine("Книга не найдена");
        }
        public void SearchBookByYear(int publicationYear)
        {
            var c = books.Find(c => c.PublicationYear == publicationYear);

            if (c != null)
                Console.WriteLine(c.ToString());
            else
                Console.WriteLine("Книга не найдена");
        }

        
        public void SearchBookByGenre(string genre)
        {
            var d = books.Find(d => d.genre == genre);
        }
        
        public void getBookCount()
        {
            var count = books.Count;

            System.Console.WriteLine("Oбщее количество книг в библиотеке:" + count.ToString());

        }        
    }
}
