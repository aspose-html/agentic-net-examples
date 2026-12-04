// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:gray;", and save to setstyle_square2_gray.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            var elements = document.QuerySelectorAll(".square2");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "gray";
            }
            document.Save("setstyle_square2_gray.html");
            System.Console.WriteLine("Processing completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}