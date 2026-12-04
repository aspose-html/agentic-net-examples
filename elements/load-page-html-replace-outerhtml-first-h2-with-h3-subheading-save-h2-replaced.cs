// Load page.html, replace outerHTML of first h2 with an h3 subheading, and save h2_replaced.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "h2_replaced.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><h2>Original Heading</h2><p>Sample content.</p></body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <h2> elements
            var h2Collection = document.GetElementsByTagName("h2");

            // Replace the outerHTML of the first <h2> with an <h3>
            if (h2Collection.Length > 0)
            {
                var firstH2 = h2Collection[0] as Aspose.Html.HTMLElement;
                if (firstH2 != null)
                {
                    firstH2.OuterHTML = "<h3>New Subheading</h3>";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Modified document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}