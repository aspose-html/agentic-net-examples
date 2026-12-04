// Detect and remove empty style tags that contain no CSS rules in the document.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with empty and non‑empty <style> tags
            string htmlContent = "<!DOCTYPE html><html><head><style>body {font-size:14px;}</style><style></style><style>   </style></head><body><p>Hello World</p></body></html>";

            // Load the HTML content (inline) – use two‑argument constructor with a dummy base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <style> elements
            Aspose.Html.Collections.HTMLCollection styles = document.GetElementsByTagName("style");

            // Iterate backwards because we will be removing nodes
            for (int i = styles.Length - 1; i >= 0; i--)
            {
                var styleElement = (Aspose.Html.Dom.Element)styles[i];
                // If the style tag has no CSS rules (empty or whitespace only), remove it
                if (string.IsNullOrWhiteSpace(styleElement.TextContent))
                {
                    var parent = styleElement.ParentNode;
                    if (parent != null)
                    {
                        parent.RemoveChild(styleElement);
                    }
                }
            }

            // Save the cleaned HTML to a file
            string outputPath = "cleaned.html";
            document.Save(outputPath);
            Console.WriteLine($"Empty <style> tags removed. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}