// Write code to convert PDF and then add a table of contents using a PDF manipulation library.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDirectory = "Output";
            Directory.CreateDirectory(outputDirectory);

            // Sample HTML with a simple Table of Contents
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Sample Document with TOC</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; }
        h1 { font-size: 24pt; }
        h2 { font-size: 18pt; margin-top: 30px; }
        ul { list-style-type: none; padding-left: 0; }
        li { margin: 5px 0; }
    </style>
</head>
<body>
    <h1>Table of Contents</h1>
    <ul>
        <li><a href='#section1'>Section 1</a></li>
        <li><a href='#section2'>Section 2</a></li>
        <li><a href='#section3'>Section 3</a></li>
    </ul>

    <h2 id='section1'>Section 1</h2>
    <p>This is the content of section 1.</p>

    <h2 id='section2'>Section 2</h2>
    <p>This is the content of section 2.</p>

    <h2 id='section3'>Section 3</h2>
    <p>This is the content of section 3.</p>
</body>
</html>";

            // Load HTML content into a document
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.FormFieldBehaviour = FormFieldBehaviour.Flattened;

            // Define output PDF path
            string outputPath = Path.Combine(outputDirectory, "SampleWithTOC.pdf");

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}