using System.Drawing;
using System.Text;

namespace Assignment_3_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region Q1
            //Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle.Print
            //both title and upperTitle to show that title did not change. 

            //string title = "clean code";

            //string upperTitle = title.ToUpper();

            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);
            #endregion

            #region Q2
            //Declare two separate string variables, both set to the literal "Clean Code".Use ReferenceEquals()
            //to check if they point to the same object in memory.


            //string x = "Clean Code";
            //string y = "Clean Code";

            //Console.WriteLine(ReferenceEquals(x, y));





            #endregion

            #region Q3
            //            Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same
            //            object.Print the final result.

            //StringBuilder sb = new StringBuilder();

            //sb.Append("Book List");
            //sb.Append(" - Updated");

            //Console.WriteLine(sb);




            #endregion

            #region Q4

            //StringBuilder sb = new StringBuilder();

            //sb.Append("Book List");
            //sb.Append(" - Updated");

            //sb.Replace("Book List", "Library");

            //Console.WriteLine(sb);




            #endregion


            #region Q5

            //string title = "Clean Code";
            //int pages = 464;

            //string result = "Book: " + title + ", Pages: " + pages;

            //Console.WriteLine(result);
            #endregion


            #region Q6
            //string title = "Clean Code";
            //int pages = 464;

            //string result = $"Book: {title}, Pages: {pages}";

            //Console.WriteLine(result);
            #endregion

        }
    }
}
