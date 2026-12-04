// Convert supplied local HTML to MHTML with HTMLDocument.Save(path, HTMLSaveFormat.MHTML).

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.mhtml";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Save the document as MHTML
            document.Save(outputPath, Aspose.Html.Saving.HTMLSaveFormat.MHTML);

            System.Console.WriteLine($"Conversion completed. MHTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}