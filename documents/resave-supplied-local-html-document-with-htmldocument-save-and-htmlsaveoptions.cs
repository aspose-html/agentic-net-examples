// Resave a supplied local HTML document with HTMLDocument.Save and HTMLSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(
                    sourcePath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>",
                    System.Text.Encoding.UTF8);
            }

            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            document.Save(outputPath, options);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}