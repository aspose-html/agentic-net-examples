// Load HTMLDocument, create FormEditor for form index 0, retrieve comments textarea using GetElement<TextAreaElement>, assign text, save SerializeInputValue true.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a form and a textarea
            string htmlContent = "<!DOCTYPE html><html><body><form><textarea name='comments'></textarea></form></body></html>";

            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);

                // Retrieve the textarea element (first textarea in the form)
                Aspose.Html.Forms.TextAreaElement textarea = formEditor.GetElement<Aspose.Html.Forms.TextAreaElement>(0);

                // Assign text to the textarea
                textarea.Value = "Sample comment text";

                // Prepare save options with SerializeInputValue enabled
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions
                {
                    SerializeInputValue = true
                };

                // Define output path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

                // Save the modified document
                document.Save(outputPath, saveOptions);

                Console.WriteLine("Document saved successfully to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}