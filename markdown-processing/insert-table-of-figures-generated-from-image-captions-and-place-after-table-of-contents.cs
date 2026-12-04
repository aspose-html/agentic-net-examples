// Insert a table of figures generated from image captions and place it after the table of contents.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a Table of Contents and images with captions (alt attribute)
            string htmlContent = @"
                <html>
                <head><title>Sample Document</title></head>
                <body>
                    <h1 id='toc'>Table of Contents</h1>
                    <p>Introduction...</p>
                    <img src='https://example.com/image1.png' alt='Figure 1: Sample Image 1' width='200' height='150' />
                    <p>Some text...</p>
                    <img src='https://example.com/image2.png' alt='Figure 2: Sample Image 2' width='200' height='150' />
                    <p>Conclusion...</p>
                </body>
                </html>";

            // Load the HTML document from the inline string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create the "Table of Figures" heading
            var tocFiguresHeading = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
            tocFiguresHeading.SetAttribute("id", "table-of-figures");
            tocFiguresHeading.AppendChild(document.CreateTextNode("Table of Figures"));

            // Create the list that will hold figure entries
            var figuresList = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            figuresList.SetAttribute("id", "figures-list");

            // Get all <img> elements in the document
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over images and add entries to the list based on the alt attribute (caption)
            for (int i = 0; i < images.Length; i++)
            {
                var img = (Aspose.Html.Dom.Element)images[i];
                string alt = img.GetAttribute("alt");
                string src = img.GetAttribute("src");

                if (!string.IsNullOrEmpty(alt))
                {
                    // Create a list item for this figure
                    var li = (Aspose.Html.HTMLElement)document.CreateElement("li");

                    // Create a link to the image (optional)
                    var a = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
                    a.SetAttribute("href", src);
                    a.AppendChild(document.CreateTextNode(alt));

                    li.AppendChild(a);
                    figuresList.AppendChild(li);
                }
            }

            // Locate the Table of Contents heading (first <h1> element)
            Aspose.Html.Collections.HTMLCollection h1Elements = document.GetElementsByTagName("h1");
            if (h1Elements.Length > 0)
            {
                var tocHeading = (Aspose.Html.Dom.Element)h1Elements[0];
                var parent = tocHeading.ParentNode;

                // Insert the "Table of Figures" heading after the TOC heading
                parent.InsertBefore(tocFiguresHeading, tocHeading.NextSibling);
                // Insert the figures list after the new heading
                parent.InsertBefore(figuresList, tocFiguresHeading.NextSibling);
            }

            // Save the modified document to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}