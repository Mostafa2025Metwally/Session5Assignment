namespace Session5Assignment
{
    public class Book
    {
        //Q1_________________________________________________________________________________________________
        private string password = "secret";

        //Q2_________________________________________________________________________________________________
        internal int copiesInStock = 5;

        //Q3_________________________________________________________________________________________________
        public string Title = "C#";

        //Q4_________________________________________________________________________________________________
        public Genre Genre { get; set; }

    }

    //Q4_________________________________________________________________________________________________
    public enum Genre { 
        Fiction, 
        NonFiction, 
        Science }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            //Q1_________________________________________________________________________________________________
            //Console.WriteLine(password);
            /*
             * An error happens "The name 'password' does not exist in the current context",
             *because private access modifier protects data from being accessed directly outside its class.
            */


            //Q2_________________________________________________________________________________________________
            Console.WriteLine(book.copiesInStock);
            /*
             *5
             *because internal access modifier allows the class member to be accessed whithen the same project
             */


            //Q3_________________________________________________________________________________________________
            Console.WriteLine(book.Title);


            //Q4_________________________________________________________________________________________________
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);


            //Q4_________________________________________________________________________________________________
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.Science);
            Console.WriteLine((int)Genre.NonFiction);


            //Q5_________________________________________________________________________________________________
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);


            //Q6_________________________________________________________________________________________________
            Genre genre2 = Genre.Fiction;
            Console.WriteLine(genre2.ToString());


            //Q7_________________________________________________________________________________________________
            string genreText = "Science";
            Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre3);


            //Q8_________________________________________________________________________________________________
            string genreText1 = "Mystery";
            bool flag = Enum.TryParse<Genre>(genreText1, out Genre genre4);

            if (flag)
            {
                Console.WriteLine(genre4);
            }
            else
                Console.WriteLine("Unkown genre");
        }
    }
}