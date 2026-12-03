using System;

#region Assignment

// Create a Book class with a Title (string) and Pages (int)
class Book
{
    public string Title;
    public int Pages;
}

class Program
{
    static void Main()
    {
        // Q01: Create a Book object, store it in a variable of type object, and print it
        object obj = new Book { Title = "C# Basics", Pages = 464 };
        Console.WriteLine(obj);   // prints the type name: Book

        // Q02: Call ToString(), Equals() (with itself), GetHashCode(), and GetType() on book
        Book book = new Book { Title = "C# Basics", Pages = 464 };
        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());

        // Q03: int pages = "464"; is it compile-time, runtime, or logical error? Fix it.
        // int pages = "464";
        // Compile-time error (CS0029): cannot convert string to int.
        int pages = 464;   // fix
        Console.WriteLine(pages);

        // Q04: Divide 10 by 0 in try, catch and print a message, then print "Done" in finally
        int zero = 0;
        try
        {
            int result = 10 / zero;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }

        // Q05: Declare int pages = 300 and store it in a double without a cast
        int pagesInt = 300;
        double pagesDouble = pagesInt;   // implicit conversion
        Console.WriteLine(pagesDouble);

        // Q06: Declare double price = 49.99 and convert it into an int using a cast
        double price = 49.99;
        int priceInt = (int)price;   // explicit cast, the decimal part is cut off
        Console.WriteLine(priceInt);   // 49

        // Q07: Convert string pagesText = "464" into an int using the Convert class
        string pagesText = "464";
        int pagesFromText = Convert.ToInt32(pagesText);
        Console.WriteLine(pagesFromText);

        // Q08: Convert "2023" using int.Parse(), then use int.TryParse() on "abc"
        string yearText = "2023";
        int year = int.Parse(yearText);
        Console.WriteLine(year);

        string badText = "abc";
        if (int.TryParse(badText, out int badNumber))
            Console.WriteLine(badNumber);
        else
            Console.WriteLine("Invalid number");

        // Q09: Convert int pages = 464 into a string using ToString() and print its type
        int bookPages = 464;
        string bookPagesText = bookPages.ToString();
        Console.WriteLine(bookPagesText.GetType());   // System.String

        // Q10: Box int copies = 100 into an object, unbox it into a new int, print both
        int copies = 100;
        object boxed = copies;       // boxing
        int unboxed = (int)boxed;    // unboxing
        Console.WriteLine(boxed);
        Console.WriteLine(unboxed);
    }
}

#endregion
