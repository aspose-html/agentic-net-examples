// Resave supplied local HTML with HTMLSaveOptions.SerializeInputValue enabled to persist current form values.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with a form if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Form</title></head>
<body>
<form>
    <input type=""text"" name=""sample"" value="""" />
</form>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (HTMLDocument doc = new HTMLDocument(inputPath))
            {
                // Get the first input element and set its value
                HTMLCollection inputElements = doc.GetElementsByTagName("input");
                if (inputElements.Length > 0)
                {
                    HTMLInputElement input = (HTMLInputElement)inputElements[0];
                    input.Value = "Text";
                }

                // Configure save options to serialize input values
                HTMLSaveOptions options = new HTMLSaveOptions();
                options.SerializeInputValue = true;

                // Save the modified document
                doc.Save(outputPath, options);
            }

            Console.WriteLine($"HTML saved to '{outputPath}' with form values persisted.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}