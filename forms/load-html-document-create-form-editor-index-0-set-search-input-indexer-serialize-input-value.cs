// Load HTMLDocument, create FormEditor for form index 0, set search input via indexer, persist using SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><form id='f'><input type='search' name='search' value=''></form></body></html>";
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(html, string.Empty))
            {
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);
                Aspose.Html.Forms.FormElement element = editor["search"];
                Aspose.Html.Forms.InputElement input = element as Aspose.Html.Forms.InputElement;
                if (input != null)
                {
                    input.Value = "Aspose";
                }

                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;
                doc.Save("output.html", options);
                Console.WriteLine("Document saved with serialized input value.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}