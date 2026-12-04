// Load HTML, set inline border on first table element, and save modified HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = "<html><body><table><tr><td>Cell</td></tr></table></body></html>";

            // Load HTML from string (use two-argument constructor to avoid file-not-found errors)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first table element
            var tableElement = document.QuerySelector("table");
            if (tableElement != null)
            {
                // Set an inline border attribute
                tableElement.SetAttribute("border", "1");
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}