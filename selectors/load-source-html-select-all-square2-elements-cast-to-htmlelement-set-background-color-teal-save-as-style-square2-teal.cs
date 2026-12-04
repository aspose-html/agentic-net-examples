// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), cast each match to HTMLElement and set Style.BackgroundColor to teal, and save to style_square2_teal.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_square2_teal.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<div class='square2'>Box1</div>" +
                                    "<div class='square2'>Box2</div>" +
                                    "<div class='other'>No Change</div>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with class 'square2'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            // Change background color to teal
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "teal";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}