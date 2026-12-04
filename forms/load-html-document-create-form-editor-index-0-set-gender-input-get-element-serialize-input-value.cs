// Load HTMLDocument, create FormEditor for form index 0, set gender input via GetElement<InputElement>, save with SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a form and a gender input
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='gender' value=''></form></body></html>";
            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);
                // Get the first input element (assumed to be the gender field) and set its value
                Aspose.Html.Forms.InputElement genderInput = editor.GetElement<Aspose.Html.Forms.InputElement>(0);
                genderInput.Value = "Male";

                // Prepare save options to serialize input values
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Save the modified document
                string outputPath = "output.html";
                doc.Save(outputPath, saveOptions);
                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}