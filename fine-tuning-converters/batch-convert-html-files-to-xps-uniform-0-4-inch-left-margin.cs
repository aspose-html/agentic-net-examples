// Batch convert a set of HTML files to XPS, applying a uniform 0.4‑inch left margin to each file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output folders
            string inputFolder = "InputHtml";
            string outputFolder = "OutputXps";

            // Ensure output directory exists
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create a sample input folder and file if none exist (for demonstration)
            if (!System.IO.Directory.Exists(inputFolder) || System.IO.Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                System.IO.Directory.CreateDirectory(inputFolder);
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                System.IO.File.WriteAllText(samplePath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>This is a sample HTML file.</p></body></html>");
            }

            // Process each HTML file in the input folder
            foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Configure XPS save options with white background and 0.4‑inch left margin
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.BackgroundColor = System.Drawing.Color.White;
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(
                            Aspose.Html.Drawing.Length.FromInches(8.5),
                            Aspose.Html.Drawing.Length.FromInches(11)),
                        new Aspose.Html.Drawing.Margin(
                            Aspose.Html.Drawing.Length.FromInches(0.4),   // left margin
                            Aspose.Html.Drawing.Length.FromInches(0),     // top margin
                            Aspose.Html.Drawing.Length.FromInches(0),     // right margin
                            Aspose.Html.Drawing.Length.FromInches(0)      // bottom margin
                        )
                    );

                    // Determine output XPS file path
                    string outputPath = System.IO.Path.Combine(
                        outputFolder,
                        System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".xps");

                    // Convert HTML to XPS
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}