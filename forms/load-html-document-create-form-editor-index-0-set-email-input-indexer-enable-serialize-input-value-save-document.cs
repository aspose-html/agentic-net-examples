// Load HTMLDocument, create FormEditor for form index 0, set email input via indexer, enable SerializeInputValue, save document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><form><input type=\"email\" name=\"email\" /></form></body></html>";
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, string.Empty))
            {
                // Create FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);

                // Set the value of the email input
                var formElement = editor["email"];
                if (formElement != null)
                {
                    Aspose.Html.Forms.InputElement input = formElement as Aspose.Html.Forms.InputElement;
                    if (input != null)
                    {
                        input.Value = "test@example.com";
                    }
                }

                // Save the document with SerializeInputValue enabled
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;
                string outputPath = "output.html";
                doc.Save(outputPath, options);
                Console.WriteLine("Document saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}