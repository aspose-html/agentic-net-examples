// Load page.html, change TextContent of header element to new text, and save header_text_updated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "header_text_updated.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Old Header</header></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var headers = document.GetElementsByTagName("header");
            foreach (Aspose.Html.Dom.Element header in headers)
            {
                header.TextContent = "New Header Text";
            }

            document.Save(outputPath);
            Console.WriteLine($"Updated file saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}