// Load input.html, set first list item border style solid and border color rgb(200,30,100), save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the first <li> element
            HTMLCollection liCollection = document.GetElementsByTagName("li");
            if (liCollection.Length > 0)
            {
                HTMLElement firstLi = (HTMLElement)liCollection[0];
                firstLi.Style.BorderStyle = "solid";
                firstLi.Style.BorderColor = "rgb(200,30,100)";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}