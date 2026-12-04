// Serialize input values only for text fields by customizing HTMLSaveOptions before saving HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><form>" +
                                 "<input type=\"text\" name=\"txt1\"/>" +
                                 "<input type=\"password\" name=\"pwd1\"/>" +
                                 "<input type=\"checkbox\" name=\"chk1\"/>" +
                                 "<input type=\"hidden\" name=\"hid1\"/>" +
                                 "</form></body></html>";

            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var inputElements = doc.GetElementsByTagName("input");

            for (int i = 0; i < inputElements.Length; i++)
            {
                var input = (Aspose.Html.HTMLInputElement)inputElements[i];
                if (input.Type != null && input.Type.Equals("text", StringComparison.OrdinalIgnoreCase))
                {
                    input.Value = "Sample Text";
                }
            }

            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            string outputPath = "output.html";
            doc.Save(outputPath, saveOptions);

            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}