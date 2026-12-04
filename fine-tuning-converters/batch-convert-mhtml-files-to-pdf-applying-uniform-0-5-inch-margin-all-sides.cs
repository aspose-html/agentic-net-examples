// Batch convert a set of MHTML files to PDF, applying a uniform 0.5‑inch margin on all sides.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputMhtml";
            string outputFolder = "OutputPdf";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a sample MHTML file if none exist (for demonstration)
            string[] existingFiles = Directory.GetFiles(inputFolder, "*.mhtml", SearchOption.TopDirectoryOnly);
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.mhtml");
                File.WriteAllText(samplePath, "<html><body><h1>Sample MHTML</h1></body></html>");
            }

            string[] mhtmlFiles = Directory.GetFiles(inputFolder, "*.mhtml", SearchOption.TopDirectoryOnly);
            foreach (string mhtmlPath in mhtmlFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(mhtmlPath);
                string pdfPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                // Configure PDF save options with 0.5‑inch margins on all sides
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Length.FromInches(0.5));
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(options.PageSetup.AnyPage.Size, margin);

                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
                }

                Console.WriteLine($"Converted '{mhtmlPath}' to PDF at '{pdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}