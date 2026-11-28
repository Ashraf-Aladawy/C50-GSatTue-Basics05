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

            book.title = "C#";
            Console.WriteLine(book.title);
            #endregion
        }
    }
}
