// Load HTMLDocument, create FormEditor for form index 0, set hidden sessionId input via GetElement<InputElement>, save with SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><form><input type=\"hidden\" name=\"sessionId\" value=\"\"/></form></body></html>";
            string outputPath = "output.html";

            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(html, string.Empty))
            {
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);
                Aspose.Html.Forms.InputElement input = editor.GetElement<Aspose.Html.Forms.InputElement>(0);
                input.Value = "12345";

                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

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