// Configure JavaScript handling to Discard via ResourceHandlingOptions and save the HTML and linked resources to a folder.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputFolder = "input";
            string inputFileName = "sample.html";
            string inputPath = Path.Combine(inputFolder, inputFileName);
            Directory.CreateDirectory(inputFolder);
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""script.js""></script>
</head>
<body>
    <h1>Hello World</h1>
    <img src=""image.png"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(inputPath, htmlContent);
            // Create dummy linked resources
            File.WriteAllText(Path.Combine(inputFolder, "script.js"), "console.log('test');");
            File.WriteAllBytes(Path.Combine(inputFolder, "image.png"), new byte[0]);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure save options to discard JavaScript resources
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = ResourceHandling.Discard;

            // Define output folder and file
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            string outputPath = Path.Combine(outputFolder, "saved.html");

            // Save HTML and linked resources
            document.Save(outputPath, options);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}