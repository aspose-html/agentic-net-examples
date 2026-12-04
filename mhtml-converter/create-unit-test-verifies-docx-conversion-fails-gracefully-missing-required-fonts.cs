// Create a unit test that verifies conversion to DOCX fails gracefully when required fonts are missing.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML that references a missing font file
            string inputPath = "input.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'MissingFont';
    src: url('missingfont.ttf');
}
body { font-family: 'MissingFont'; }
</style>
</head>
<body>
<p>This text uses a font that does not exist.</p>
</body>
</html>";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Define output DOCX path
            string outputPath = "output.docx";

            // Set DOCX save options
            DocSaveOptions saveOptions = new DocSaveOptions();

            // Attempt conversion – expected to fail due to missing font
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, saveOptions, outputPath);

            // If conversion succeeds, report unexpected result
            Console.WriteLine("Conversion succeeded unexpectedly. Check font handling settings.");
        }
        catch (Exception ex)
        {
            // Expected failure path – report graceful handling
            Console.WriteLine("Conversion failed as expected: " + ex.Message);
        }
    }
}