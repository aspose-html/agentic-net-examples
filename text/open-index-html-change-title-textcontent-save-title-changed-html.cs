// Open index.html, change TextContent of element id 'title' to 'New Title', and save title_changed.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "index.html";
            string outputPath = "title_changed.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1 id=\"title\">Old Title</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'title' and change its text
            Aspose.Html.Dom.Element titleElement = document.GetElementById("title");
            if (titleElement != null)
            {
                titleElement.TextContent = "New Title";
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}