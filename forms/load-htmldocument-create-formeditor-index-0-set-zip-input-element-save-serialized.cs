// Load HTMLDocument, create FormEditor for form index 0, set zip input using GetElement<InputElement>, save serialized.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Forms;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing a zip input
            string htmlContent = @"<!DOCTYPE html>
<html>
<body>
<form>
    <input type=""zip"" name=""zipCode"" />
</form>
</body>
</html>";

            // Load HTML document from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create FormEditor for the first form (index 0)
                FormEditor editor = FormEditor.Create(document, 0);

                // Get the first input element in the form and set its value
                InputElement zipInput = editor.GetElement<InputElement>(0);
                zipInput.Value = "12345";

                // Prepare save options to serialize input values
                HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Define output path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

                // Save the modified document
                document.Save(outputPath, saveOptions);

                Console.WriteLine($"Document saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}