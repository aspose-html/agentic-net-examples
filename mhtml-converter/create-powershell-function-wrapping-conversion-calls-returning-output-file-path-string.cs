// Create a PowerShell function that wraps conversion calls and returns the output file path as a string.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>");

            // Define output PDF path
            string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            // Generate PowerShell function that wraps the conversion
            string psFunction = @"
function Convert-HTMLToPdf {
    param(
        [Parameter(Mandatory=$true)][string]$HTMLPath,
        [Parameter(Mandatory=$true)][string]$PdfPath
    )
    # Load the Aspose.Html assembly (adjust the path if necessary)
    Add-Type -Path 'Aspose.Html.dll'

    # Perform conversion using Aspose.Html
    $document = New-Object Aspose.Html.HTMLDocument $HTMLPath
    $options = New-Object Aspose.Html.Saving.PdfSaveOptions
    [Aspose.Html.Converters.Converter]::ConvertHTML($document, $options, $PdfPath)

    return $PdfPath
}
".Trim();

            // Output the PowerShell function definition
            Console.WriteLine("Generated PowerShell function:");
            Console.WriteLine(psFunction);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}