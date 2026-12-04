// Serialize input values only for checkbox elements by customizing HTMLSaveOptions before saving HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a text input and a checkbox
            string htmlContent = "<!DOCTYPE html><html><body><form>" +
                                 "<input type='text' id='txt1' value='Hello'>" +
                                 "<input type='checkbox' id='chk1' value='Agree' checked>" +
                                 "</form></body></html>";

            // Load HTML from string
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all input elements
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

                // Clear values of non‑checkbox inputs
                for (int i = 0; i < inputElements.Length; i++)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[i];
                    if (!string.Equals(input.Type, "checkbox", StringComparison.OrdinalIgnoreCase))
                    {
                        input.Value = string.Empty;
                    }
                }

                // Configure save options to serialize input values
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Save the modified HTML
                string outputPath = "output.html";
                doc.Save(outputPath, saveOptions);
                System.Console.WriteLine($"HTML saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}