// Load HTMLDocument, create FormEditor for form index 0, append additional text to notes textarea, save serialized inputs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing a textarea named "notes"
            string htmlContent = "<html><body><form><textarea name='notes'>Original</textarea></form></body></html>";
            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);

                // Get the textarea element named "notes" and append additional text
                Aspose.Html.Forms.TextAreaElement notes = editor.GetElement<Aspose.Html.Forms.TextAreaElement>("notes");
                notes.Value = notes.Value + " appended text";

                // Save the document with serialized input values
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;
                string outputPath = "output.html";
                doc.Save(outputPath, options);
            }

            Console.WriteLine("Document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}