// Load page.html, create a select named 'options' and append to body, and save select_created.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure input file exists
            string inputPath = "page.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

            // Create a <select> element with name="options"
            Aspose.Html.HTMLElement select = (Aspose.Html.HTMLElement)document.CreateElement("select");
            select.SetAttribute("name", "options");

            // Append the <select> to the body
            body.AppendChild(select);

            // Prepare save options (embed JavaScript resources)
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the modified document
            string outputPath = "select_created.html";
            document.Save(outputPath, options);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}