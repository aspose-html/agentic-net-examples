// Convert an HTML file to a DOCX document using default DocSaveOptions via the one‑line Converter method.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "sample.html";
                string outputPath = "sample.docx";

                if (!System.IO.File.Exists(sourcePath))
                {
                    string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
                    System.IO.File.WriteAllText(sourcePath, htmlContent);
                }

                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);
                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}