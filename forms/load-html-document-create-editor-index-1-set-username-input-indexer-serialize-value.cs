// Load HTMLDocument, create FormEditor for form index 1, set username input via indexer, persist values with HTMLSaveOptions.SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<form id='f1'></form>" +
                                 "<form id='login'><input type='text' name='username' value=''></form>" +
                                 "</body></html>";

            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 1);
                editor["username"].Value = "JohnDoe";

                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                string outputPath = "output.html";
                doc.Save(outputPath, options);
            }

            Console.WriteLine("Document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}