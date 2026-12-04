// Validate that the output BMP file size is greater than zero after conversion to ensure successful rendering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML content
            string htmlContent = "<html><body><h1>Hello BMP</h1></body></html>";
            string htmlPath = "sample.html";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Define output BMP path
            string bmpPath = "output.bmp";

            // Set up image save options for BMP
            var bmpOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            bmpOptions.UseAntialiasing = true;

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert HTML to BMP
            Aspose.Html.Converters.Converter.ConvertHTML(document, bmpOptions, bmpPath);

            // Validate that the BMP file size is greater than zero
            long fileSize = new System.IO.FileInfo(bmpPath).Length;
            if (fileSize > 0)
            {
                Console.WriteLine($"BMP conversion succeeded, file size: {fileSize} bytes");
            }
            else
            {
                Console.WriteLine("BMP conversion failed, file size is zero.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}