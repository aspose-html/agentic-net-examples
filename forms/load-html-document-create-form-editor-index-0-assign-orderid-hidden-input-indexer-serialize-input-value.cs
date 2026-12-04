// Load HTMLDocument, create FormEditor for form index 0, assign orderId hidden input via indexer, persist with SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a hidden input named "orderId"
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='hidden' name='orderId' value=''></form></body></html>";

            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(document, 0);

                // Get the hidden input element by its name and set its value
                Aspose.Html.Forms.InputElement orderInput = editor.GetElement<Aspose.Html.Forms.InputElement>("orderId");
                orderInput.Value = "12345";

                // Save the document, ensuring input values are serialized
                string outputPath = "output.html";
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions
                {
                    SerializeInputValue = true
                };
                document.Save(outputPath, saveOptions);

                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}