// Create a <div class="toc-container"> before the first h1 element and save updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Title</h1><p>Paragraph</p></body></html>";

            // Load HTML document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Find the first <h1> element
            Aspose.Html.Collections.HTMLCollection h1Collection = doc.GetElementsByTagName("h1");
            Aspose.Html.HTMLElement firstH1 = null;
            if (h1Collection.Length > 0)
            {
                firstH1 = (Aspose.Html.HTMLElement)h1Collection[0];
            }

            // Create the <div class="toc-container">
            Aspose.Html.HTMLElement tocDiv = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            tocDiv.SetAttribute("class", "toc-container");

            // Insert the div before the first h1, or append if no h1 found
            if (firstH1 != null)
            {
                body.InsertBefore(tocDiv, firstH1);
            }
            else
            {
                body.AppendChild(tocDiv);
            }

            // Save the updated HTML
            string outputPath = "output.html";
            doc.Save(outputPath);

            Console.WriteLine($"Updated HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}