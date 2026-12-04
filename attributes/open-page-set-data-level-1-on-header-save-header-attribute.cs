// Open page.html, set data-level='1' on header element, and save header_attribute.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "page.html";
            string outputPath = "header_attribute.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Title</header></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <header> element
            Aspose.Html.Collections.HTMLCollection headers = document.GetElementsByTagName("header");
            if (headers.Length > 0)
            {
                Aspose.Html.HTMLElement header = (Aspose.Html.HTMLElement)headers[0];
                // Set the data-level attribute to "1"
                header.SetAttribute("data-level", "1");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}