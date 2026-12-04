// Open page.html, set body innerHTML to a wrapper div with paragraph, and save wrapper_body.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "wrapper_body.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><head><title>Sample</title></head><body><h1>Original</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var body = document.Body;
            body.InnerHTML = "<div><p>Wrapped paragraph</p></div>";
            document.Save(outputPath);
            Console.WriteLine("Saved modified HTML to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}