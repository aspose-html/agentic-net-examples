// Load HTML, create a div element, set its class attribute, append to body, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a new <div> element
            Aspose.Html.Dom.Element div = document.CreateElement("div");
            // Set class attribute
            div.SetAttribute("class", "myDiv");

            // Append the div to the <body>
            Aspose.Html.Dom.Element body = document.QuerySelector("body");
            if (body != null)
            {
                body.AppendChild(div);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}