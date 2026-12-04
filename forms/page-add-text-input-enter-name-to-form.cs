// Open page.html, add a text input with placeholder 'Enter name' to form, and save input_added.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "input_added.html";

            // Ensure the input file exists; create a minimal sample if it does not.
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><form id=\"myForm\"></form></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document.
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Find the first <form> element.
                HTMLCollection formElements = doc.GetElementsByTagName("form");
                if (formElements.Length == 0)
                {
                    throw new InvalidOperationException("No <form> element found in the document.");
                }

                Aspose.Html.HTMLFormElement form = (Aspose.Html.HTMLFormElement)formElements[0];

                // Create a new <input> element.
                Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)doc.CreateElement("input");
                input.SetAttribute("type", "text");
                input.SetAttribute("placeholder", "Enter name");

                // Append the input to the form.
                form.AppendChild(input);

                // Save the modified document.
                HTMLSaveOptions options = new HTMLSaveOptions();
                options.SerializeInputValue = true;
                doc.Save(outputPath, options);
            }

            Console.WriteLine("Input element added and document saved to '{0}'.", outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}