// Load HTMLDocument, create FormEditor for form index 0, set each textarea value to N/A, save serialized.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with a form containing textareas
            string htmlContent = "<html><body><form><textarea name='t1'></textarea><textarea name='t2'></textarea></form></body></html>";
            string baseUri = "about:blank";

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create FormEditor for the first form (index 0)
            var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);

            // Set each textarea value to "N/A"
            Aspose.Html.Collections.HTMLCollection textareaCollection = document.GetElementsByTagName("textarea");
            for (int i = 0; i < textareaCollection.Length; i++)
            {
                var textarea = (Aspose.Html.HTMLTextAreaElement)textareaCollection[i];
                textarea.Value = "N/A";
            }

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