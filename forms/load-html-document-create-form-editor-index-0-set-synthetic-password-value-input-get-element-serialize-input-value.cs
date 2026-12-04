// Load HTMLDocument, create FormEditor for form index 0, set a supplied synthetic password value in the input using GetElement<InputElement>, save with SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><form><input type='password' name='pwd'></form></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.html";

            using Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);
            Aspose.Html.Forms.InputElement input = editor.GetElement<Aspose.Html.Forms.InputElement>(0);
            input.SetPasswordValue("syntheticPassword");

            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            doc.Save(outputPath, saveOptions);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}