// Load supplied local HTML, select a supplied dropdown value through FormEditor.GetElement<SelectElement>, and save the populated HTML with serialized form values.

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
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file with a form and a dropdown if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Form</title></head>
<body>
    <form id='myForm'>
        <label for='mySelect'>Choose an option:</label>
        <select name='mySelect' id='mySelect'>
            <option value='option1'>Option 1</option>
            <option value='option2'>Option 2</option>
            <option value='option3'>Option 3</option>
        </select>
    </form>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve the first form element in the document
            Aspose.Html.Collections.HTMLCollection formElements = document.GetElementsByTagName("form");
            Aspose.Html.HTMLFormElement form = (Aspose.Html.HTMLFormElement)formElements[0];

            // Create a FormEditor for the form
            Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(form);

            // Get the select element by its name attribute and set the desired value
            Aspose.Html.Forms.SelectElement select = editor.GetElement<Aspose.Html.Forms.SelectElement>("mySelect");
            select.Value = "option2";

            // Save the modified HTML with serialized form values
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            document.Save(outputPath, saveOptions);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}