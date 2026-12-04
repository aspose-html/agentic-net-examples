// Log each successful conversion with source path, destination path, and timestamp to a CSV audit file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputImages";
            string csvPath = "audit.csv";

            // Ensure directories exist
            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create CSV file with header if it does not exist
            if (!System.IO.File.Exists(csvPath))
            {
                System.IO.File.WriteAllText(csvPath, "Source,Destination,Timestamp" + System.Environment.NewLine);
            }

            // Create a minimal sample HTML file if none exist
            string[] existingFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
            if (existingFiles.Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>";
                System.IO.File.WriteAllText(samplePath, sampleContent);
            }

            // Track processed files
            HashSet<string> processedFiles = new HashSet<string>();

            // Poll a bounded number of times
            for (int i = 0; i < 5; i++)
            {
                string[] htmlFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
                foreach (string htmlPath in htmlFiles)
                {
                    if (processedFiles.Contains(htmlPath))
                        continue;

                    try
                    {
                        string fileName = System.IO.Path.GetFileNameWithoutExtension(htmlPath);
                        string outputPath = System.IO.Path.Combine(outputFolder, fileName + ".jpeg");

                        using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                        {
                            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                        }

                        // Log successful conversion
                        string logLine = $"{htmlPath},{outputPath},{System.DateTime.Now:O}";
                        System.IO.File.AppendAllText(csvPath, logLine + System.Environment.NewLine);

                        processedFiles.Add(htmlPath);
                    }
                    catch (Exception ex)
                    {
                        System.Console.WriteLine("Error processing file '" + htmlPath + "': " + ex.Message);
                    }
                }

                // Wait before next iteration
                System.Threading.Thread.Sleep(200);
            }

            System.Console.WriteLine("Processing completed.");
        }
        catch (Exception e)
        {
            System.Console.WriteLine("Fatal error: " + e.Message);
        }
    }
}