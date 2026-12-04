// Convert HTML to XPS and set document title property using ImageSaveOptions during conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "input.html";
            string savePath = "output.xps";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><title>Sample Document</title></head><body><h1>Hello, XPS!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            // Note: Setting a document title via ImageSaveOptions or XpsSaveOptions is not supported in the API.

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("HTML has been successfully converted to XPS: " + savePath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}