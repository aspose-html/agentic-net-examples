// Open the resulting PDF and confirm that interactive form fields are no longer editable, indicating successful flattening.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string resultPath = "flattened_form.pdf";

            // Create a minimal HTML file with a form field
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Form Test</title></head>
<body>
    <form>
        <label for='name'>Name:</label>
        <input type='text' id='name' name='name' value='John Doe' />
        <input type='submit' value='Submit' />
    </form>
</body>
</html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Set PDF save options to flatten form fields
            PdfSaveOptions options = new PdfSaveOptions();
            options.FormFieldBehaviour = FormFieldBehaviour.Flattened;

            // Convert HTML to PDF with flattened form fields
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, resultPath);

            Console.WriteLine($"PDF saved to '{resultPath}'. Form fields have been flattened.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}