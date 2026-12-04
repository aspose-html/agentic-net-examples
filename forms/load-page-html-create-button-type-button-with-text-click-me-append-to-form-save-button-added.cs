// Load page.html, create a button type 'button' with text 'Click Me', append to form, and save button_added.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "page.html";
            string outputPath = "button_added.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><form id=\"myForm\"></form></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the existing HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Locate the first <form> element in the document
            HTMLCollection forms = document.GetElementsByTagName("form");
            if (forms.Length == 0)
            {
                throw new InvalidOperationException("No <form> element found in the document.");
            }
            HTMLFormElement form = (HTMLFormElement)forms[0];

            // Create a new <button> element
            HTMLButtonElement button = (HTMLButtonElement)document.CreateElement("button");
            button.SetAttribute("type", "button");
            button.TextContent = "Click Me";

            // Append the button to the form
            form.AppendChild(button);

            // Prepare save options (embed JavaScript resources)
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = ResourceHandling.Embed;

            // Save the modified document
            document.Save(outputPath, options);

            Console.WriteLine("Button added and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}