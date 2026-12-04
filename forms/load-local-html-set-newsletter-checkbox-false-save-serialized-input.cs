// Load supplied local HTML, set the newsletter checkbox with FormEditor.GetElement<InputElement> and SetCheckboxValue(false), then save using HTMLSaveOptions.SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form><input type=\"checkbox\" name=\"newsletter\" checked></form></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a FormEditor for the document
            Aspose.Html.Forms.FormEditor formEditor = Aspose.Html.Forms.FormEditor.CreateNew(document);

            // Get the checkbox input element by its name and uncheck it
            Aspose.Html.Forms.InputElement checkbox = formEditor.GetElement<Aspose.Html.Forms.InputElement>("newsletter");
            checkbox.SetCheckboxValue(false);

            // Save the modified document with input values serialized
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Checkbox unchecked and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}