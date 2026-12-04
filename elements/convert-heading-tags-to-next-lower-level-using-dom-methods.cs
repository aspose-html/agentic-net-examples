// Convert all heading tags to the next lower level using DOM methods and save as headingsAdjusted.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <body>
                        <h1>Title 1</h1>
                        <h2>Subtitle 1</h2>
                        <h3>Section 1</h3>
                        <h4>Subsection 1</h4>
                        <h5>Detail 1</h5>
                        <h6>Minor 1</h6>
                    </body>
                </html>";

            // Load HTML document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Adjust heading levels (h1->h2, h2->h3, ..., h5->h6)
            for (int level = 1; level <= 5; level++)
            {
                string oldTag = "h" + level;
                string newTag = "h" + (level + 1);

                Aspose.Html.Collections.HTMLCollection collection = doc.GetElementsByTagName(oldTag);
                int count = collection.Length;

                // Iterate over a snapshot of elements to avoid modification issues
                for (int i = 0; i < count; i++)
                {
                    Aspose.Html.Dom.Element oldElement = collection[i];
                    // Create new heading element
                    var newHeading = (Aspose.Html.HTMLHeadingElement)doc.CreateElement(newTag);

                    // Move all child nodes to the new heading
                    while (oldElement.FirstChild != null)
                    {
                        newHeading.AppendChild(oldElement.FirstChild);
                    }

                    // Replace old heading with the new one in the DOM
                    Aspose.Html.Dom.Node parent = oldElement.ParentNode;
                    parent.ReplaceChild(newHeading, oldElement);
                }
            }

            // Save the modified document
            string outputPath = "headingsAdjusted.html";
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}