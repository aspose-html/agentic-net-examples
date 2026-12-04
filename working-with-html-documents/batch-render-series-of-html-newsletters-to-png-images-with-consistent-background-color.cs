// Batch render a series of HTML newsletters to PNG images with consistent background color.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample newsletters
            List<string> inputFiles = new List<string>();
            List<string> outputFiles = new List<string>();

            string[] htmlContents = new string[]
            {
                "<html><body><h1>Newsletter 1</h1><p>Welcome to our first newsletter.</p></body></html>",
                "<html><body><h1>Newsletter 2</h1><p>Latest updates and news.</p></body></html>",
                "<html><body><h1>Newsletter 3</h1><p>Thank you for reading.</p></body></html>"
            };

            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlBatch");
            Directory.CreateDirectory(tempDir);

            for (int i = 0; i < htmlContents.Length; i++)
            {
                string inputPath = Path.Combine(tempDir, $"newsletter{i + 1}.html");
                File.WriteAllText(inputPath, htmlContents[i]);
                inputFiles.Add(inputPath);

                string outputPath = Path.Combine(tempDir, $"newsletter{i + 1}.png");
                outputFiles.Add(outputPath);
            }

            // Batch convert each HTML newsletter to PNG with a consistent background color
            for (int i = 0; i < inputFiles.Count; i++)
            {
                string documentPath = inputFiles[i];
                string savePath = outputFiles[i];

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.BackgroundColor = System.Drawing.Color.Beige;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}