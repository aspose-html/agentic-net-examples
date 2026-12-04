// Capture conversion exceptions and log error messages with source file path for troubleshooting.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputImages";

            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            var processedFiles = new System.Collections.Generic.HashSet<string>();

            for (int iteration = 0; iteration < 5; iteration++)
            {
                string[] htmlFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
                foreach (string htmlPath in htmlFiles)
                {
                    if (processedFiles.Contains(htmlPath))
                        continue;

                    try
                    {
                        var document = new Aspose.Html.HTMLDocument(htmlPath);
                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                        string fileName = System.IO.Path.GetFileNameWithoutExtension(htmlPath);
                        string outputPath = System.IO.Path.Combine(outputFolder, fileName + ".jpg");

                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                        processedFiles.Add(htmlPath);
                        System.Console.WriteLine($"Converted: {htmlPath} -> {outputPath}");
                    }
                    catch (System.Exception ex)
                    {
                        System.Console.Error.WriteLine($"Error converting file '{htmlPath}': {ex.Message}");
                    }
                }

                System.Threading.Thread.Sleep(200);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}