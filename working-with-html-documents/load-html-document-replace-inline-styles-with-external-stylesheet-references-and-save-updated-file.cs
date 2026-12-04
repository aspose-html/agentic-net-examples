// Load an HTML document, replace inline styles with external stylesheet references, and save the updated file.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string inputPath = "input.html";
            string outputPath = "output.html";
            string cssPath = "styles.css";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div style=\"color:red; font-weight:bold;\">Hello World</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find all elements with an inline style attribute
            Aspose.Html.Collections.NodeList styledElements = document.QuerySelectorAll("[style]");

            // Prepare CSS content
            StringBuilder cssBuilder = new StringBuilder();

            for (int i = 0; i < styledElements.Length; i++)
            {
                Element element = (Element)styledElements[i];
                string styleValue = element.GetAttribute("style");
                if (string.IsNullOrEmpty(styleValue))
                    continue;

                // Generate a unique class name
                string className = "cls" + i;

                // Append CSS rule
                cssBuilder.AppendLine($".{className} {{ {styleValue} }}");

                // Preserve existing classes if any
                string existingClass = element.GetAttribute("class");
                if (!string.IsNullOrEmpty(existingClass))
                {
                    className = existingClass + " " + className;
                }

                // Set the new class attribute and remove the inline style
                element.SetAttribute("class", className);
                element.RemoveAttribute("style");
            }

            // Write the external CSS file
            File.WriteAllText(cssPath, cssBuilder.ToString());

            // Add a <link> element to reference the external stylesheet
            Element head = (Element)document.GetElementsByTagName("head")[0];
            Element link = (Element)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);
            head.AppendChild(link);

            // Save the updated HTML document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}