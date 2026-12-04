// Replace deprecated <font> tags with equivalent CSS style attributes throughout the document.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing deprecated <font> tags
            string htmlContent = "<html><body>" +
                                 "<p>This is a <font color=\"red\" size=\"4\" face=\"Arial\">sample</font> text.</p>" +
                                 "<div><font color=\"#0000FF\">Another example</font></div>" +
                                 "</body></html>";

            // Load the HTML document from the string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <font> elements
            HTMLCollection fontCollection = document.GetElementsByTagName("font");

            // Iterate backwards to safely replace nodes while iterating
            for (int i = fontCollection.Length - 1; i >= 0; i--)
            {
                Aspose.Html.HTMLElement fontElement = (Aspose.Html.HTMLElement)fontCollection[i];

                // Create a <span> element to replace the <font>
                Aspose.Html.HTMLElement spanElement = (Aspose.Html.HTMLElement)document.CreateElement("span");

                // Transfer inner HTML
                spanElement.InnerHTML = fontElement.InnerHTML;

                // Build equivalent CSS style from <font> attributes
                string style = "";

                if (fontElement.HasAttribute("color"))
                {
                    style += $"color:{fontElement.GetAttribute("color")};";
                }

                if (fontElement.HasAttribute("size"))
                {
                    // Simple mapping: treat size value as pixel size (for demonstration)
                    style += $"font-size:{fontElement.GetAttribute("size")}px;";
                }

                if (fontElement.HasAttribute("face"))
                {
                    style += $"font-family:{fontElement.GetAttribute("face")};";
                }

                if (!string.IsNullOrEmpty(style))
                {
                    spanElement.SetAttribute("style", style);
                }

                // Replace the <font> element with the new <span> element
                Node parentNode = fontElement.ParentNode;
                parentNode.ReplaceChild(spanElement, fontElement);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine($"Document processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}