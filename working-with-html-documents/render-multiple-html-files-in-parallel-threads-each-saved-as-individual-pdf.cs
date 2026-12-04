// Render multiple HTML files in parallel threads, each saved as an individual PDF file.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "html_inputs");
            Directory.CreateDirectory(inputDir);

            string[] htmlFiles = new string[]
            {
                Path.Combine(inputDir, "sample1.html"),
                Path.Combine(inputDir, "sample2.html"),
                Path.Combine(inputDir, "sample3.html")
            };

            string[] htmlContents = new string[]
            {
                "<html><body><h1>Sample 1</h1></body></html>",
                "<html><body><h1>Sample 2</h1></body></html>",
                "<html><body><h1>Sample 3</h1></body></html>"
            };

            for (int i = 0; i < htmlFiles.Length; i++)
            {
                if (!File.Exists(htmlFiles[i]))
                {
                    File.WriteAllText(htmlFiles[i], htmlContents[i]);
                }
            }

            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "pdf_outputs");
            Directory.CreateDirectory(outputDir);

            ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
            Parallel.ForEach(htmlFiles, parallelOptions, htmlPath =>
            {
                try
                {
                    var document = new Aspose.Html.HTMLDocument(htmlPath);
                    string pdfPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");
                    var device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath);
                    var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                    renderer.Render(device, document);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing '{htmlPath}': {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}