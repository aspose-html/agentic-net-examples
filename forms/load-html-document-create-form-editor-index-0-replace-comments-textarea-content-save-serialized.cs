// Load HTMLDocument, create FormEditor for form index 0, replace content of comments textarea, save serialized.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a form and a textarea named "comments"
            string htmlContent = "<!DOCTYPE html><html><body><form><textarea name=\"comments\">Old comment</textarea></form></body></html>";
            // Load the HTML document from the string (base URI is a placeholder)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a FormEditor for the first form (index 0)
            var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);

            // Locate the textarea with name "comments" and replace its content
            Aspose.Html.Collections.HTMLCollection textareas = document.GetElementsByTagName("textarea");
            for (int i = 0; i < textareas.Length; i++)
            {
                var textarea = textareas[i] as Aspose.Html.HTMLTextAreaElement;
                if (textarea != null && textarea.GetAttribute("name") == "comments")
                {
                    textarea.Value = "New comment content";
                    break;
                }
            }

            // Save the modified document with serialized input values
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            string outputPath = "output.html";
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}