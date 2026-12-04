// Load HTMLDocument, create FormEditor for form index 0, bulk assign name, address, phone via Fill, save serialized values.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<!DOCTYPE html><html><body><form><input type='text' name='name'/><input type='text' name='address'/><input type='text' name='phone'/></form></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var editor = Aspose.Html.Forms.FormEditor.Create(document, 0);
            editor.GetElement<Aspose.Html.Forms.InputElement>("name").Value = "John Doe";
            editor.GetElement<Aspose.Html.Forms.InputElement>("address").Value = "123 Main St";
            editor.GetElement<Aspose.Html.Forms.InputElement>("phone").Value = "555-1234";
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.SerializeInputValue = true;
            string outputPath = "output.html";
            document.Save(outputPath, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}