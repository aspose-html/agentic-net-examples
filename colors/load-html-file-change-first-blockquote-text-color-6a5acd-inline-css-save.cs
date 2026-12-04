// Load an HTML file, change the first blockquote's text color to #6A5ACD via inline CSS, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><blockquote>Original text</blockquote></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <blockquote> element
            Aspose.Html.Collections.HTMLCollection blockquotes = document.GetElementsByTagName("blockquote");
            if (blockquotes.Length > 0)
            {
                var blockquote = blockquotes[0] as Aspose.Html.HTMLElement;
                if (blockquote != null)
                {
                    // Change its text color via inline CSS
                    blockquote.Style.Color = "#6A5ACD";
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}