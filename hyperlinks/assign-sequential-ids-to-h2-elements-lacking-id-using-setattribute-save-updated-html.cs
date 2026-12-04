// Assign sequential ids to h2 elements lacking an id using SetAttribute, then save updated HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"<html><body>
<h2>First heading</h2>
<h2 id=""existing"">Second heading</h2>
<h2>Third heading</h2>
</body></html>";

            // Load HTML document from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all h2 elements
            Aspose.Html.Collections.HTMLCollection h2Elements = document.GetElementsByTagName("h2");

            int idCounter = 1;
            for (int i = 0; i < h2Elements.Length; i++)
            {
                Aspose.Html.HTMLElement h2 = (Aspose.Html.HTMLElement)h2Elements[i];
                // Assign a new id if the element does not already have one
                // Check existence by attempting to get the attribute; if null or empty, set it
                string existingId = h2.GetAttribute("id");
                if (string.IsNullOrEmpty(existingId))
                {
                    h2.SetAttribute("id", "h2-" + idCounter);
                    idCounter++;
                }
            }

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "updated.html");

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}