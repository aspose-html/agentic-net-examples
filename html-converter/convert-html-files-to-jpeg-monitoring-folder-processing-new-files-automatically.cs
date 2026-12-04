// Convert HTML files to JPEG by monitoring a folder and processing new files automatically.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputJpeg";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file if none exist
            string sampleHtmlPath = Path.Combine(inputFolder, "sample.html");
            if (!File.Exists(sampleHtmlPath))
            {
                File.WriteAllText(sampleHtmlPath, "<html><body><h1>Hello, Aspose!</h1></body></html>");
            }

            HashSet<string> processedFiles = new HashSet<string>();

            for (int i = 0; i < 5; i++)
            {
                foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
                {
                    if (!processedFiles.Contains(htmlPath))
                    {
                        using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                        {
                            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                            string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");
                            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                        }
                        processedFiles.Add(htmlPath);
                    }
                }
                Thread.Sleep(200);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}