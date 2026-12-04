// Iterate through Forms collection, change each input value, and save as forms_updated.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "forms.html";
            string outputPath = "forms_updated.html";

            // Create a minimal HTML file with a form if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Form</title></head>
<body>
    <form id='sampleForm'>
        <input type='text' name='firstName' value='John' />
        <input type='text' name='lastName' value='Doe' />
        <input type='email' name='email' value='john.doe@example.com' />
    </form>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath, string.Empty))
            {
                // Get all input elements in the document
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

                // Iterate and change each input's value
                for (int i = 0; i < inputElements.Length; i++)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[i];
                    input.Value = "UpdatedValue";
                }

                // Prepare save options to serialize input values
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                // Save the modified document
                doc.Save(outputPath, options);
            }

            Console.WriteLine("Form inputs updated and saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}