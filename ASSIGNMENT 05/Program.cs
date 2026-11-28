namespace ASSIGNMENT_05
{
    using System;

    enum Genre { Fiction, NonFiction, Science }

    class Book
    {
        // Q1: private - accessible only inside Book
        private string password = "secret";

        // Q2: internal - accessible anywhere in the same (project)
        internal int copiesInStock = 5;

        // Q3
        public string Title;

        // Q4
        public Genre Genre { get; set; }
    }

    class Program
    {
        static void Main()
        {
            Book book = new Book();


            // Console.WriteLine(book.password);    // Q1: uncommenting this gives compile error :
                                                   //Book.password' is inaccessible due to its protection level.

            // Q2: compiles, because Main and Book are in the same project.
            Console.WriteLine(book.copiesInStock);

            // Q3
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);

            // Q4
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            // Q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            // Q6
            int genreNumber = 1;
            Genre fromInt = (Genre)genreNumber;
            Console.WriteLine(fromInt); // NonFiction

            // Q7
            Genre genre = Genre.Fiction;
            string genreStr = genre.ToString();
            Console.WriteLine(genreStr);

            // Q8
            string genreText = "Science";
            Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsed);

            // Q9
            string badText = "Mystery";
            if (Enum.TryParse(badText, out Genre result))
                Console.WriteLine(result);
            else
                Console.WriteLine("Unknown genre");
        }
    }
}

