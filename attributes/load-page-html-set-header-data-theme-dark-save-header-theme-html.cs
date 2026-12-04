// Load page.html, set data-theme='dark' on header element, and save header_theme.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "header_theme.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Header</header><p>Content</p></body></html>"
                );
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <header> element
            Aspose.Html.Collections.HTMLCollection headers = document.GetElementsByTagName("header");
            if (headers.Length > 0)
            {
                Aspose.Html.Dom.Element header = headers[0] as Aspose.Html.Dom.Element;
                if (header != null)
                {
                    // Set the data-theme attribute to 'dark'
                    header.SetAttribute("data-theme", "dark");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}