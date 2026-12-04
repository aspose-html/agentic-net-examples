// Load HTMLDocument, create FormEditor for form index 0, assign promoCode input via indexer, save serialized.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing an input named "promoCode"
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='promoCode' value=''></form></body></html>";

            // Load the HTML document from the inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a FormEditor for the first form (index 0)
            var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);

            // Get the input element by its name and set its value
            var promoInput = formEditor.GetElement<Aspose.Html.Forms.InputElement>("promoCode");
            promoInput.Value = "PROMO123";

            // Prepare HTML save options to serialize input values
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath, saveOptions);

            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}