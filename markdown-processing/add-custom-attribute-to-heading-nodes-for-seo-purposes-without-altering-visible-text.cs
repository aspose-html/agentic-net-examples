// Add a custom attribute to heading nodes for SEO purposes without altering visible text.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML document from inline content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            var body = doc.Body;

            // Create and configure an <h1> element
            var h1 = (Aspose.Html.HTMLElement)doc.CreateElement("h1");
            h1.TextContent = "Welcome to My Site";
            h1.SetAttribute("data-seo", "true");
            body.AppendChild(h1);

            // Create and configure an <h2> element
            var h2 = (Aspose.Html.HTMLElement)doc.CreateElement("h2");
            h2.TextContent = "About Us";
            h2.SetAttribute("data-seo", "true");
            body.AppendChild(h2);

            // Save the modified document
            string outputPath = "result.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}