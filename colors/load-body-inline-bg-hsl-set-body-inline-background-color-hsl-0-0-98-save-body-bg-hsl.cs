// Load body_inline_bg_hsl.html, set <body> inline background-color hsl(0,0%,98%), save body_bg_hsl.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_inline_bg_hsl.html";
            string outputPath = "body_bg_hsl.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the <body> element and set inline background color
            Aspose.Html.HTMLElement body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
            if (body != null)
            {
                body.SetAttribute("style", "background-color:hsl(0,0%,98%);");
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}