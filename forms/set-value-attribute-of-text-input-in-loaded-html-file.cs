// Set the value attribute of a text input element in a loaded HTML file and save as inputValueSet.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "inputValueSet.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><input type=\"text\" /></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (HTMLDocument doc = new HTMLDocument(inputPath))
            {
                // Get the first <input> element
                HTMLCollection inputElements = doc.GetElementsByTagName("input");
                if (inputElements.Length > 0)
                {
                    HTMLInputElement input = (HTMLInputElement)inputElements[0];
                    // Set the value attribute
                    input.Value = "Text";
                }

                // Save the modified document with input value serialized
                HTMLSaveOptions saveOptions = new HTMLSaveOptions
                {
                    SerializeInputValue = true
                };
                doc.Save(outputPath, saveOptions);
            }

            Console.WriteLine("Input value set and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}