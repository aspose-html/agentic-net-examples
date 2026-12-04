// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute style to "background-color:green;", and save to setstyle_type_text_green.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Ensure the input file exists
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<input type='text' value='First'/>" +
                                    "<input type='password'/>" +
                                    "<input type='text' value='Second'/>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            // Set background color to green for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "green";
            }

            // Save the modified document
            string outputPath = "setstyle_type_text_green.html";
            document.Save(outputPath);

            Console.WriteLine("Document processed and saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}