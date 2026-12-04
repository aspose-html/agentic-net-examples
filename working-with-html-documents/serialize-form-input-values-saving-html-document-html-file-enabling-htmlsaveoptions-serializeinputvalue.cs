// Serialize form input values when saving an HTML document to another HTML file by enabling HTMLSaveOptions.SerializeInputValue.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='myInput'></form></body></html>";
            using Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, string.Empty);
            Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");
            if (inputElements.Length > 0)
            {
                Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[0];
                input.Value = "Text";
            }

            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            string outputPath = "output.html";
            doc.Save(outputPath, saveOptions);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}