// Identify inline style definitions and move them to an external stylesheet for cleaner markup.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with inline styles
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p style=\"color:red; font-weight:bold;\">Hello World</p><div style=\"margin:10px; background:#eee;\">Box</div></body></html>";
            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element and append it to <head>
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(styleElement);

            // Find all elements with a "style" attribute
            Aspose.Html.Collections.NodeList styledElements = document.QuerySelectorAll("[style]");
            int classCounter = 1;
            for (int i = 0; i < styledElements.Length; i++)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)styledElements[i];
                string inlineStyle = element.GetAttribute("style");
                if (string.IsNullOrEmpty(inlineStyle))
                    continue;

                // Generate a unique class name
                string className = "cls" + classCounter++;
                // Append CSS rule to the <style> element
                string rule = $".{className} {{ {inlineStyle} }}\n";
                styleElement.TextContent += rule;

                // Preserve existing class attribute if any
                string existingClass = element.GetAttribute("class");
                string newClassValue = string.IsNullOrEmpty(existingClass) ? className : existingClass + " " + className;
                element.SetAttribute("class", newClassValue);

                // Remove the inline style attribute
                element.RemoveAttribute("style");
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}