// Load supplied local HTML, set the agreeTerms checkbox with FormEditor.GetElement<InputElement> and SetCheckboxValue(true), then save using HTMLSaveOptions.SerializeInputValue.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Forms;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<body>
<form id='myForm'>
<input type='checkbox' name='agreeTerms' id='agreeTerms' />
</form>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Create a FormEditor for the first form in the document
                FormEditor editor = FormEditor.Create(document, 0);

                // Get the checkbox input element by its name and set it to checked
                InputElement checkbox = editor.GetElement<InputElement>("agreeTerms");
                checkbox.SetCheckboxValue(true);

                // Save the document with input values serialized
                HTMLSaveOptions options = new HTMLSaveOptions();
                options.SerializeInputValue = true;
                document.Save(outputPath, options);
            }

            Console.WriteLine("Checkbox set and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}