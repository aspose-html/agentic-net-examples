// Select the navigation menu using CSS selector "#nav" and set its font size to 16px.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><nav id=\"nav\">Menu</nav></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                var navElement = document.QuerySelector("#nav");
                if (navElement != null)
                {
                    navElement.SetAttribute("style", "font-size:16px;");
                }

                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}