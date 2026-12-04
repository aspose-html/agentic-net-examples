// Load HTML, select element by ID, set a custom attribute via SetAttribute, and save the updated file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div id=""myElement"">Original Content</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the element by ID and set a custom attribute
            Aspose.Html.Dom.Element element = document.QuerySelector("#myElement");
            if (element != null)
            {
                element.SetAttribute("data-custom", "newValue");
            }

            // Save the updated document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}