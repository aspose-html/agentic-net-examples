// Load HTML via RequestMessage constructor, enable SerializeInputValue, and save form values as saved_form.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load HTML from a URL
            using (var doc = new Aspose.Html.HTMLDocument("https://example.com"))
            {
                // Get all input elements
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

                // Set a value for the first input element (if any)
                if (inputElements.Length > 0)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[0];
                    input.Value = "Sample Text";
                }

                // Enable serialization of input values
                var options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                // Save the modified document
                string outputPath = "saved_form.html";
                doc.Save(outputPath, options);
                Console.WriteLine($"Document saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}