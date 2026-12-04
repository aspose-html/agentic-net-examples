// Load an HTML file, replace all <i> tags with <em> tags, and save the updated file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>Hello <i>world</i>! This is a <i>test</i>.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get all <i> elements
                HTMLCollection iElements = document.GetElementsByTagName("i");

                // Iterate backwards to safely replace nodes
                for (int idx = iElements.Length - 1; idx >= 0; idx--)
                {
                    Element iElement = iElements[idx];

                    // Create a new <em> element
                    HTMLElement emElement = (HTMLElement)document.CreateElement("em");

                    // Copy inner HTML from the <i> element
                    emElement.InnerHTML = ((HTMLElement)iElement).InnerHTML;

                    // Replace the <i> element with the new <em> element
                    iElement.ParentNode.ReplaceChild(emElement, iElement);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("HTML file processed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}