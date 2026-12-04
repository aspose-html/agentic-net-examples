// Configure HtmlDocument to ignore script errors during page loading.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with a script that throws an error
            if (!File.Exists(inputPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Test</title>
    <script>
        // This script will cause an error
        nonExistentFunction();
    </script>
</head>
<body>
    <h1>Hello, World!</h1>
</body>
</html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Configure behavior to allow scripts (errors will be ignored during loading)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Optionally limit script execution time to avoid long-running errors
            Aspose.Html.Services.IRuntimeService runtime = config.GetService<Aspose.Html.Services.IRuntimeService>();
            runtime.JavaScriptTimeout = TimeSpan.FromSeconds(5);

            // Load the document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Access the body element and change its background color
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            body.Style.BackgroundColor = "lightgreen";

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}