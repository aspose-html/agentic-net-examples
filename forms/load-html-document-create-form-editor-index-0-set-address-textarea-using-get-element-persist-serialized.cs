// Load HTMLDocument, create FormEditor for form index 0, set address textarea using GetElement<TextAreaElement>, persist serialized.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing a textarea named "address"
            string htmlContent = "<!DOCTYPE html><html><body><form><textarea name=\"address\"></textarea></form></body></html>";
            string baseUri = "about:blank";

            // Load the HTML document from the inline string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(document, 0);

                // Get the textarea element by its name and set its value
                Aspose.Html.Forms.TextAreaElement textarea = editor.GetElement<Aspose.Html.Forms.TextAreaElement>("address");
                textarea.Value = "123 Main St";

                // Prepare save options to serialize input values into the output HTML
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Save the modified document
                string outputPath = "output.html";
                document.Save(outputPath, saveOptions);
            }

            Console.WriteLine("Document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}