// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute title to "Section", and save to title_type_text_section.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_type_text_section.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<input type='text' />" +
                                    "<input type='password' />" +
                                    "<input type='text' />" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with type='text'
            var elements = document.QuerySelectorAll("[type='text']");

            // Set title attribute to "Section" for each selected element
            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)elements[i];
                element.SetAttribute("title", "Section");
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