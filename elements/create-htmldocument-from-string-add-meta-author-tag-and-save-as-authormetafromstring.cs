// Create an HTMLDocument from a string, add a meta author tag, and save as authorMetaFromString.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";

            // Create HTMLDocument from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get or create <head> element
            Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Create <meta name="author" content="John Doe">
            Aspose.Html.HTMLMetaElement meta = document.CreateElement("meta") as Aspose.Html.HTMLMetaElement;
            meta.SetAttribute("name", "author");
            meta.SetAttribute("content", "John Doe");
            head.AppendChild(meta);

            // Save the modified document
            string outputPath = "authorMetaFromString.html";
            document.Save(outputPath);

            // Optional: display resulting HTML
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}