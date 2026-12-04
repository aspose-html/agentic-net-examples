// Create an HTML document, add a form with input fields, and save as HTML for testing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Form Test</title></head><body></body></html>";
            // Create document from inline content
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create form element
            var form = (Aspose.Html.HTMLElement)doc.CreateElement("form");
            form.SetAttribute("action", "#");
            form.SetAttribute("method", "post");

            // Create input element
            var input = (Aspose.Html.HTMLElement)doc.CreateElement("input");
            input.SetAttribute("type", "text");
            input.SetAttribute("name", "username");
            input.SetAttribute("placeholder", "Enter username");

            // Append input to form
            form.AppendChild(input);

            // Append form to body
            doc.Body.AppendChild(form);

            // Save document as HTML
            string outputPath = "output.html";
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions
            {
                SerializeInputValue = true
            };
            doc.Save(outputPath, saveOptions);

            System.Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}