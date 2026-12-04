// Load HTMLDocument, create FormEditor for form index 0, set firstName and lastName inputs via indexer, save serialized.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><form><input type=\"text\" name=\"firstName\" /><input type=\"text\" name=\"lastName\" /></form></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, string.Empty))
            {
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(document, 0);
                editor["firstName"].Value = "John";
                editor["lastName"].Value = "Doe";

                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                string outputPath = "output.html";
                document.Save(outputPath, options);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}