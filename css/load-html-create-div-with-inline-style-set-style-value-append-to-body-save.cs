// Load HTML, create a div with inline style attribute, set style value, append to body, then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <body> element
            var body = document.QuerySelector("body") as Aspose.Html.HTMLElement;

            if (body != null)
            {
                // Create a <div> element
                var div = (Aspose.Html.HTMLElement)document.CreateElement("div");

                // Set inline style attribute
                div.SetAttribute("style", "color: blue; background-color: yellow;");

                // Append the <div> to the body
                body.AppendChild(div);
            }

            // Save the modified document
            document.Save("output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}