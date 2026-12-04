// Load HTMLDocument, create FormEditor for form index 0, fill dictionary with locale-specific strings, save with SerializeInputValue.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Forms;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a form and two input fields
            string htmlContent = "<html><body><form><input type='text' name='firstName' /><input type='text' name='lastName' /></form></body></html>";
            // Load the HTML document from the inline content
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                FormEditor editor = FormEditor.Create(document, 0);

                // Locale‑specific values to fill the form fields
                Dictionary<string, string> fieldValues = new Dictionary<string, string>
                {
                    { "firstName", "John" },
                    { "lastName", "Doe" }
                };

                // Populate the form fields using the editor
                foreach (KeyValuePair<string, string> kvp in fieldValues)
                {
                    // Get the input element by its name
                    InputElement input = editor.GetElement<InputElement>(kvp.Key);
                    if (input != null)
                    {
                        input.Value = kvp.Value;
                    }
                }

                // Save the modified document with input values serialized
                HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;
                string outputPath = "output.html";
                document.Save(outputPath, saveOptions);
                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}