// Insert visible table of contents, then convert HTML to PDF and save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define HTML content with a simple visible Table of Contents
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Sample Document with TOC</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; }
        .toc { margin-bottom: 30px; }
        .toc h2 { margin-bottom: 10px; }
        .toc ul { list-style-type: none; padding-left: 0; }
        .toc li { margin: 5px 0; }
    </style>
</head>
<body>
    <div class='toc'>
        <h2>Table of Contents</h2>
        <ul>
            <li><a href='#section1'>Section 1</a></li>
            <li><a href='#section2'>Section 2</a></li>
            <li><a href='#section3'>Section 3</a></li>
        </ul>
    </div>

    <h1 id='section1'>Section 1</h1>
    <p>This is the first section of the document.</p>

    <h1 id='section2'>Section 2</h1>
    <p>This is the second section of the document.</p>

    <h1 id='section3'>Section 3</h1>
    <p>This is the third section of the document.</p>
</body>
</html>";

            // Output PDF path
            string outputPath = "output.pdf";

            // Ensure the output directory exists
            string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Load HTML from the string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set PDF save options (default options are sufficient)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF and save to the specified path
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"PDF successfully created at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}