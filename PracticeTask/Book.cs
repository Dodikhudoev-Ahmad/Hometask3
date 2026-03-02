using System;

namespace PracticeTask
{
    public class Book
    {
        public string? bookTitle;
        public string? author;
        public int? PublicationYear;
        public string? genre;
        
        public Book(string bookTitle, string author, int PublicationYear, string genre)
        {
            this.bookTitle = bookTitle;
            this.author = author;
            this.PublicationYear = PublicationYear;
            this.genre = genre;
        }
        public string getFullBookDetail()
        {
            return $"Title: {bookTitle}\nAuthor: {author}\nPublicationYear: {PublicationYear}\nGenre: {genre}\n";
        }

        public string? getBookTitle()
        {
            return this.bookTitle;
        }

    }
}
