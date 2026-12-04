// Load an HTML document, replace all external script src attributes with local copies, and save.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Ensure a sample input file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""https://example.com/sample.js""></script>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <script> elements
            Aspose.Html.Collections.HTMLCollection scriptElements = document.GetElementsByTagName("script");

            // Prepare HTTP client for downloading external scripts
            using (HttpClient httpClient = new HttpClient())
            {
                // Ensure local scripts folder exists
                string scriptsFolder = "scripts";
                Directory.CreateDirectory(scriptsFolder);

                // Iterate over script elements
                for (int i = 0; i < scriptElements.Length; i++)
                {
                    Aspose.Html.Dom.Element scriptElement = (Aspose.Html.Dom.Element)scriptElements[i];
                    string src = scriptElement.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        try
                        {
                            // Determine local file name
                            Uri uri = new Uri(src);
                            string fileName = Path.GetFileName(uri.LocalPath);
                            if (string.IsNullOrEmpty(fileName))
                            {
                                // Fallback if URL does not contain a file name
                                fileName = $"script_{i}.js";
                            }

                            string localPath = Path.Combine(scriptsFolder, fileName);

                            // Download the external script
                            byte[] scriptData = httpClient.GetByteArrayAsync(src).Result;
                            File.WriteAllBytes(localPath, scriptData);

                            // Update the src attribute to point to the local copy (use forward slashes)
                            string relativePath = Path.Combine(scriptsFolder, fileName).Replace('\\', '/');
                            scriptElement.SetAttribute("src", relativePath);
                        }
                        catch (Exception downloadEx)
                        {
                            Console.WriteLine($"Failed to download script '{src}': {downloadEx.Message}");
                        }
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}