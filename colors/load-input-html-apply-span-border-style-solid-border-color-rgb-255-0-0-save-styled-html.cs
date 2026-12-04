// Load input.html, apply span border style solid and border color rgb(255,0,0) via HTMLElement.Style, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><span>Example Text</span></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <span> elements
            HTMLCollection spans = document.GetElementsByTagName("span");
            for (int i = 0; i < spans.Length; i++)
            {
                Node node = spans[i];
                if (node is Aspose.Html.HTMLElement element)
                {
                    element.Style.BorderStyle = "solid";
                    element.Style.BorderColor = "rgb(255,0,0)";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}