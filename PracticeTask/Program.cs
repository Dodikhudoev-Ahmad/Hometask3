using PracticeTask;
Library library = new Library();

Book book1 = new("Book1", "Ahmad", 2000, "Historic1");
Book book2 = new("Book2", "Ahmad2", 2001, "Historic2");
Book book3 = new("Book3", "Ahmad3", 2002, "Historic3");


library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

var bookTitle = book1.getBookTitle();



library.RemoveBook("Book2");

library.SearchBookByAuthor("Ahmad");

library.SearchBookByYear(2000);

library.getBookCount();

var bookDetail = book1.getFullBookDetail();



Console.WriteLine(library);
Console.WriteLine(bookTitle);