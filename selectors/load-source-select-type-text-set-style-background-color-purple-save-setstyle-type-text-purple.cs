// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute style to "background-color:purple;", and save to setstyle_type_text_purple.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_type_text_purple.html";

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<input type='text' value='Sample Text'/>" +
                                    "<input type='password' value='Secret'/>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            // Set background color to purple for each selected element
            foreach (HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "purple";
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}