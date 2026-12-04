// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute style to "background-color:yellow;", and save to setstyle_type_text_yellow.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_type_text_yellow.html";

            // Create a minimal source file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<input type='text' value='sample'>" +
                                    "<input type='password' value='secret'>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            // Apply yellow background to each selected element
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "yellow";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}