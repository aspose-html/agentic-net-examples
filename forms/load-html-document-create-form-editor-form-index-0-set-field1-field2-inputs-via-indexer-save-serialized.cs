// Load HTMLDocument, create FormEditor for form index 0, set field1 and field2 inputs via indexer, save serialized.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><form><input type=\"text\" name=\"field1\"/><input type=\"text\" name=\"field2\"/></form></body></html>";
            var doc = new Aspose.Html.HTMLDocument(html, string.Empty);
            var editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);

            var field1 = editor["field1"];
            if (field1 != null)
            {
                field1.Value = "Value1";
            }

            var field2 = editor["field2"];
            if (field2 != null)
            {
                field2.Value = "Value2";
            }

            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.SerializeInputValue = true;
            string outputPath = "output.html";
            doc.Save(outputPath, options);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}