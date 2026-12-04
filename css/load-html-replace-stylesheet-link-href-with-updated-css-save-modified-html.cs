// Load HTML, replace stylesheet link href with updated.css, and save modified HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find all <link> elements and replace stylesheet href
            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var linkElement = links[i] as Aspose.Html.HTMLElement;
                if (linkElement != null && linkElement.GetAttribute("rel") == "stylesheet")
                {
                    linkElement.SetAttribute("href", "updated.css");
                }
            }

            // Save the modified HTML
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}