// Convert HTML to DOCX while preserving table structures by using default DocRenderingOptions.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.docx";

            if (!File.Exists(sourcePath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Sample Table</title>
</head>
<body>
    <h1>Example Table</h1>
    <table border=""1"">
        <tr><th>Header 1</th><th>Header 2</th></tr>
        <tr><td>Cell 1</td><td>Cell 2</td></tr>
        <tr><td>Cell 3</td><td>Cell 4</td></tr>
    </table>
</body>
</html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            DocSaveOptions options = new DocSaveOptions(); // default DocRenderingOptions are used
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, "", options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}