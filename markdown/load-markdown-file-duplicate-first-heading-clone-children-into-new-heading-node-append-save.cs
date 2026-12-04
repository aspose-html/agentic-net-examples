// Load a markdown file, duplicate the first heading by cloning its children into a new heading node, append, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string inputPath = "sample.md";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Heading\n\nThis is a paragraph.");
            }

            // Convert markdown to HTMLDocument
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Find the first heading element (h1‑h6)
                Aspose.Html.HTMLElement firstHeading = doc.QuerySelector("h1, h2, h3, h4, h5, h6") as Aspose.Html.HTMLElement;
                if (firstHeading != null)
                {
                    // Create a new heading element with the same tag name
                    Aspose.Html.HTMLHeadingElement newHeading = (Aspose.Html.HTMLHeadingElement)doc.CreateElement(firstHeading.TagName);

                    // Clone and copy all child nodes of the original heading
                    Aspose.Html.Collections.NodeList children = firstHeading.ChildNodes;
                    for (int i = 0; i < children.Length; i++)
                    {
                        Aspose.Html.Dom.Node cloned = children[i].CloneNode(true);
                        newHeading.AppendChild(cloned);
                    }

                    // Append the duplicated heading to the document body
                    doc.Body.AppendChild(newHeading);
                }

                // Save the modified document
                string outputPath = "output.html";
                doc.Save(outputPath);
                Console.WriteLine("Document saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}