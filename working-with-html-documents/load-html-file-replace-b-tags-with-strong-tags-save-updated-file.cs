// Load an HTML file, replace all <b> tags with <strong> tags, and save the updated file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>This is a <b>bold</b> word.</p><b>Another bold text</b></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <b> elements
            var bCollection = document.GetElementsByTagName("b");

            // Copy elements to a list to avoid modification during iteration
            var bElements = new List<Aspose.Html.Dom.Element>();
            for (int i = 0; i < bCollection.Length; i++)
            {
                bElements.Add((Aspose.Html.Dom.Element)bCollection[i]);
            }

            // Replace each <b> with <strong>
            foreach (var bElement in bElements)
            {
                // Create a new <strong> element
                var strongElement = document.CreateElement("strong");

                // Move all child nodes from <b> to <strong>
                while (bElement.HasChildNodes())
                {
                    var child = bElement.FirstChild;
                    bElement.RemoveChild(child);
                    strongElement.AppendChild(child);
                }

                // Preserve attributes (if any)
                for (int attrIndex = 0; attrIndex < bElement.Attributes.Length; attrIndex++)
                {
                    var attr = bElement.Attributes[attrIndex];
                    strongElement.SetAttribute(attr.Name, attr.Value);
                }

                // Replace the old <b> element with the new <strong> element
                var parent = bElement.ParentNode;
                if (parent != null)
                {
                    parent.ReplaceChild(strongElement, bElement);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}