// Load HTMLDocument, create FormEditor for form index 0, prepend test_ to each input name attribute, save serialized values.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a form and inputs
            string htmlContent = @"
                <html>
                <body>
                    <form id='myForm'>
                        <input type='text' name='firstName' value='John' />
                        <input type='email' name='email' value='john@example.com' />
                        <input type='password' name='pwd' />
                    </form>
                </body>
                </html>";

            // Load the HTML document from the string (inline content)
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first form (index 0)
            Aspose.Html.Collections.HTMLCollection formCollection = doc.GetElementsByTagName("form");
            if (formCollection.Length == 0)
                throw new InvalidOperationException("No form elements found in the document.");

            var form = (Aspose.Html.HTMLFormElement)formCollection[0];

            // Get all input elements within the form
            Aspose.Html.Collections.HTMLCollection inputCollection = form.GetElementsByTagName("input");
            for (int i = 0; i < inputCollection.Length; i++)
            {
                var input = (Aspose.Html.HTMLInputElement)inputCollection[i];
                string currentName = input.GetAttribute("name");
                if (!string.IsNullOrEmpty(currentName))
                {
                    input.SetAttribute("name", "test_" + currentName);
                }
            }

            // Create a FormEditor for the first form (index 0)
            var formEditor = Aspose.Html.Forms.FormEditor.Create(doc, 0);
            // (FormEditor can be used to set values if needed)

            // Prepare save options to serialize input values
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the modified document
            doc.Save(outputPath, saveOptions);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}