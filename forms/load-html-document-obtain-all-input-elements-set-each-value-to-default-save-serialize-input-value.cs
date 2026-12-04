// Load HTMLDocument, obtain all input elements with GetElementsByTagName("input"), set each Value to default, save with SerializeInputValue.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with input elements
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<form>" +
                                 "<input type=\"text\" name=\"first\" />" +
                                 "<input type=\"password\" name=\"second\" />" +
                                 "<input type=\"email\" name=\"third\" />" +
                                 "</form>" +
                                 "</body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, string.Empty);

            // Get all input elements
            Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

            // Set each input's value to a default string
            for (int i = 0; i < inputElements.Length; i++)
            {
                Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[i];
                input.Value = "Default";
            }

            // Prepare save options with SerializeInputValue enabled
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.SerializeInputValue = true;

            // Save the modified document
            string outputPath = "output.html";
            doc.Save(outputPath, options);

            System.Console.WriteLine("Document saved successfully to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}