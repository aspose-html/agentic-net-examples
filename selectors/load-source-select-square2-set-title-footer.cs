// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute title to "Footer", and save to title_square2_footer.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><div class='square2'>Sample</div></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll(".square2");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Footer");
            }

            document.Save("title_square2_footer.html");
            System.Console.WriteLine("Processing completed.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}