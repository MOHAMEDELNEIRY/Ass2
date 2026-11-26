using System.Text;
namespace Assigment2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1
            //string title = "clean code";
            //string upperTitle = title.ToUpper();
            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);

            // 2

            //string x = "clean code";
            //string y = "clean code";
            //Console.WriteLine(ReferenceEquals(x, y));



            // 3

            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //sb.Append(" - Updated");
            //Console.WriteLine(sb);

            // 4

            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //sb.Append(" - Updated");
            //Console.WriteLine(sb.Replace("Book List", "Library"));



            // 5
            //string title = "Clean Code";
            //int pages = 464;
            //string sentence = "Book: " + title + "Pages: " + pages;
            //Console.WriteLine(sentence);


            // 6
            //string title = "Clean Code";
            //int pages = 464;
            //string sentence = $"Book: {title}  Pages: {pages}";
            //Console.WriteLine(sentence);

            // 7
            //string title = "Clean Code";
            //int pages = 464;
            //string sentence = string.Format("Book: {0}, Pages: {1}", title, pages);
            //Console.WriteLine(sentence);


            // 8 

            //int pages = 464;
            //if(pages > 300)
            //{
            //    Console.WriteLine("Long Book");
            //}
            //else
            //{
            //    Console.WriteLine("Short Book");
            //}



            // 9

            //int pages = 464;
            //bool isAvailable = true;
            //if (pages > 300 && isAvailable)
            //{
            //    Console.WriteLine("You can borrow this book");
            //}



            // 10 
            //string title = "Refactoring";
            //switch (title) 
            //{
            //    case "Clean Code":
            //        Console.WriteLine("Great choice!");
            //        break;
            //    case "Refactoring":
            //        Console.WriteLine("Nice pick!");
            //        break;
            //    default:
            //        Console.WriteLine("Never heard of it");
            //        break;

            //}

            // 11
            //int pages = 464;
            //string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
            //Console.WriteLine(sizeLabel);


            // 12

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //for(int i = 0; i < books.Length; i++)
            //{
            //    Console.WriteLine(books[i]);
            //}



            // 13 
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //int i = 0;
            //while(i<=books.Length)
            //{
            //    Console.WriteLine(books[i]);
            //    i++;
            //}



            // 14

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //int i = 0;

            //do
            //{
            //    Console.WriteLine(books[i]);
            //    i++;
            //} while (i <= books.Length);



            // 15

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //foreach(string book in books)
            //{
            //    Console.WriteLine(book);
            //}


            // 17 

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //for (int i = 0; i < books.Length; i++)
            //{
            //    if (books[i] == "Refactoring")
            //    {
            //        break;
            //    }
            //    Console.WriteLine(books[i]);
            //}


            // 18 

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //for (int i = 0; i < books.Length; i++)
            //{
            //    if (books[i] == "The Pragmatic Programmer")
            //    {
            //        continue;
            //    }
            //    Console.WriteLine(books[i]);
            //}





            // 19

            Printbook();



        }
            static void Printbook()
        {
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            if (books.Length == 0)
            {
                return;
            }
            Console.WriteLine(books[0]);

        }

    }
}
