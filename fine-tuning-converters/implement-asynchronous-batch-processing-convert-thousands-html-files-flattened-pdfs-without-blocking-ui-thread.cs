// Implement asynchronous batch processing to convert thousands of HTML files to flattened PDFs without blocking the UI thread.

using System;

class Program
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputPdf";

            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create a minimal sample file if the folder is empty
            if (System.IO.Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                if (!System.IO.File.Exists(samplePath))
                {
                    System.IO.File.WriteAllText(samplePath, "<html><body><h1>Sample</h1></body></html>");
                }
            }

            string[] htmlFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
            var tasks = new System.Collections.Generic.List<System.Threading.Tasks.Task>();

            foreach (string htmlPath in htmlFiles)
            {
                tasks.Add(ProcessFileAsync(htmlPath, outputFolder));
            }

            await System.Threading.Tasks.Task.WhenAll(tasks);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }

    private static async System.Threading.Tasks.Task ProcessFileAsync(string htmlPath, string outputFolder)
    {
        await System.Threading.Tasks.Task.Run(() =>
        {
            try
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

                    string pdfPath = System.IO.Path.Combine(outputFolder,
                        System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");

                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
                    System.Console.WriteLine("Converted: " + pdfPath);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Failed to convert " + htmlPath + ": " + ex.Message);
            }
        });
    }
}