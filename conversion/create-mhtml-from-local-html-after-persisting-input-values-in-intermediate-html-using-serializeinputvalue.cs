// Create MHTML from supplied local HTML after persisting current input values in an HTML intermediate with HTMLSaveOptions.SerializeInputValue.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string inputHtmlPath = "input.html";
            string intermediateHtmlPath = "intermediate.html";
            string outputMhtmlPath = "output.mhtml";

            // Ensure the input HTML file exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form><input type='text' name='sample' /></form></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the original HTML document
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                // Modify input element values
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");
                if (inputElements.Length > 0)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[0];
                    input.Value = "Sample Text";
                }

                // Save intermediate HTML with input values persisted
                Aspose.Html.Saving.HTMLSaveOptions htmlSaveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                htmlSaveOptions.SerializeInputValue = true;
                doc.Save(intermediateHtmlPath, htmlSaveOptions);
            }

            // Load the intermediate HTML document
            using (Aspose.Html.HTMLDocument intermediateDoc = new Aspose.Html.HTMLDocument(intermediateHtmlPath))
            {
                // Save as MHTML
                intermediateDoc.Save(outputMhtmlPath, Aspose.Html.Saving.HTMLSaveFormat.MHTML);
            }

            Console.WriteLine("MHTML file created successfully at: " + Path.GetFullPath(outputMhtmlPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}