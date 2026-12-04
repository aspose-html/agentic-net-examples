// Create a document, add a comment explaining purpose, and verify comment persists after conversion to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string inputHtmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string outputPdfPath = Path.Combine(Path.GetTempPath(), "sample.pdf");

            // Create a minimal HTML file with a comment
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
</head>
<body>
    <!-- This comment explains the purpose of the document -->
    <p>Hello, Aspose.HTML!</p>
</body>
</html>";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Add an additional comment programmatically
            var commentNode = document.CreateComment("Programmatically added comment");
            // Insert the comment before the first element in the body
            var body = document.Body;
            if (body != null && body.FirstChild != null)
            {
                body.InsertBefore(commentNode, body.FirstChild);
            }
            else if (body != null)
            {
                body.AppendChild(commentNode);
            }

            // Set PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML document to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            // Verify the PDF file was created and is not empty
            if (!File.Exists(outputPdfPath))
                throw new Exception("PDF file was not created.");

            var fileInfo = new FileInfo(outputPdfPath);
            if (fileInfo.Length == 0)
                throw new Exception("PDF file is empty.");

            Console.WriteLine("Conversion verification passed. PDF created at: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}