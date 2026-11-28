using Assignment_4.Enums;

namespace Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*Add a private string password = "secret"; field to a Book class. Try to print it from Main
            (outside the class). What happens, and why?*/

            Book book = new Book();
            //Console.WriteLine(book.password);
            // a compile error because the password field is private and can't be accessed from outside the Book class.
            // but can only be accessed inside the class.

            #endregion

            #region Question 2
            /*Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            Why?*/

            //Console.WriteLine(book.copiesInStock);
            //// it compiles because the copiesInStock field is internal and can be accessed from the same project.
            #endregion

            #region Question 3
            //Add a public string Title; field to Book. Set it and print it from Main.

            //book.title = "C#";
            //Console.WriteLine(book.title);
            #endregion

            #region Question 4
            /*Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            assign it Genre.Science, and print it.*/

            //book.bookGenre = Genre.Science;
            //Console.WriteLine(book.bookGenre);
            #endregion

            #region Question 5
            /*Using the Genre enum above, print the underlying int value of
            Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.*/

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.

            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);
            #endregion

            #region Question 7
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion

            #region Questoin 8
            /*Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            print the result*/

            //string genreText = "Science";
            //Genre genreValue = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genreValue);
            #endregion

            #region Question 9
            /*Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
           attempt the conversion. Print "Unknown genre" if it fails.*/

            string genreText = "Mystery";
            bool isValid=Enum.TryParse<Genre>(genreText, out Genre genreValue);

            if (!isValid)
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
