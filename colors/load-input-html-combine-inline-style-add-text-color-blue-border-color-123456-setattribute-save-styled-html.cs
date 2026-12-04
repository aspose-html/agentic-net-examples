// Load input.html, combine existing inline style with new text color blue and border color #123456 via SetAttribute, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure a sample input file exists
            string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p style=\"font-size:14px;\">Hello World</p><div>No style</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("*");

            // Iterate and modify inline style
            foreach (Node node in elements)
            {
                if (node is HTMLElement element)
                {
                    string existingStyle = element.GetAttribute("style");
                    if (!string.IsNullOrEmpty(existingStyle))
                    {
                        // Ensure the style ends with a semicolon
                        if (!existingStyle.TrimEnd().EndsWith(";"))
                        {
                            existingStyle += ";";
                        }
                        string newStyle = existingStyle + "color:blue;border-color:#123456;";
                        element.SetAttribute("style", newStyle);
                    }
                }
            }

            // Save the modified document
            string outputPath = "styled.html";
            document.Save(outputPath);

            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}