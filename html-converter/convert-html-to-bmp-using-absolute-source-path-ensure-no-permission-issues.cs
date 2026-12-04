// Convert HTML to BMP using an absolute source path and ensure the file is accessed without permission issues.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = @"C:\Temp\sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(inputPath));
                System.IO.File.WriteAllText(inputPath, "<html><body><h1>Hello, World!</h1></body></html>");
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                var document = new Aspose.Html.HTMLDocument(stream, "about:blank");
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                string outputPath = @"C:\Temp\output.bmp";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}