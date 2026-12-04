// Convert blockquote sections into italic paragraphs to simplify formatting while retaining emphasis.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with blockquote elements
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <h1>Welcome</h1>
                        <blockquote>This is a quoted text.</blockquote>
                        <p>Regular paragraph.</p>
                        <blockquote>Another quote.</blockquote>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all blockquote elements
            Aspose.Html.Collections.HTMLCollection blockquotes = document.GetElementsByTagName("blockquote");
            int count = blockquotes.Length;

            // Replace each blockquote with an italic paragraph
            for (int i = 0; i < count; i++)
            {
                var blockquote = (Aspose.Html.HTMLElement)blockquotes[i];

                // Create new <p> element
                var paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
                paragraph.SetAttribute("style", "font-style:italic;");

                // Preserve inner HTML of the blockquote
                paragraph.InnerHTML = blockquote.InnerHTML;

                // Replace blockquote with the new paragraph
                var parent = blockquote.ParentNode;
                parent.ReplaceChild(paragraph, blockquote);
            }

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the modified document
            document.Save(outputPath);

            // Output result to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}