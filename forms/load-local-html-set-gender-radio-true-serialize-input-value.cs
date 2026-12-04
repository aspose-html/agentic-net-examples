// Load supplied local HTML, set the gender radio control using InputElement.SetRadioValue(true), and save with HTMLSaveOptions.SerializeInputValue.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string htmlPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form>" +
                                    "<input type=\"radio\" name=\"gender\" value=\"male\"/>Male" +
                                    "<input type=\"radio\" name=\"gender\" value=\"female\"/>Female" +
                                    "</form></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the local HTML document
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Get all input elements
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

                // Assume the first input is the gender radio we want to set
                if (inputElements.Length > 0)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[0];
                    // Set the radio button as checked by adding the "checked" attribute
                    input.SetAttribute("checked", "checked");
                }

                // Configure save options to serialize input values
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                // Save the modified document
                doc.Save(outputPath, options);
            }

            Console.WriteLine("HTML document processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}