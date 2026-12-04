// Replace empty alt attributes with descriptive text derived from surrounding caption elements.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<figure>
    <img src='sample.png' alt=''>
    <figcaption>Sample Image Caption</figcaption>
</figure>
<img src='orphan.png' alt=''>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        // Try to find a <figcaption> within the nearest ancestor <figure>
                        Aspose.Html.Dom.Node parent = img.ParentNode;
                        Aspose.Html.HTMLElement captionElement = null;

                        while (parent != null)
                        {
                            if (parent.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                            {
                                Aspose.Html.Dom.Element parentElem = parent as Aspose.Html.Dom.Element;
                                if (parentElem != null && string.Equals(parentElem.TagName, "figure", StringComparison.OrdinalIgnoreCase))
                                {
                                    // Search children of <figure> for <figcaption>
                                    Aspose.Html.Collections.NodeList children = parentElem.ChildNodes;
                                    for (int i = 0; i < children.Length; i++)
                                    {
                                        Aspose.Html.Dom.Node child = children[i];
                                        if (child.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                                        {
                                            Aspose.Html.Dom.Element childElem = child as Aspose.Html.Dom.Element;
                                            if (childElem != null && string.Equals(childElem.TagName, "figcaption", StringComparison.OrdinalIgnoreCase))
                                            {
                                                captionElement = childElem as Aspose.Html.HTMLElement;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                }
                            }
                            parent = parent.ParentNode;
                        }

                        string autoAlt = captionElement != null ? captionElement.InnerHTML : "Image";
                        img.SetAttribute("alt", autoAlt);
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Processed HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}