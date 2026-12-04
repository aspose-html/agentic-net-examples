// Implement error handling that catches conversion exceptions and logs source file path for failed MHTML.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string sourcePath = "sample.mht";
        string outputPath = "output.docx";

        try
        {
            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<html><body><p>Sample MHTML content</p></body></html>";
                File.WriteAllText(sourcePath, htmlContent, Encoding.UTF8);
            }

            using (Stream stream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine($"Conversion succeeded. Output saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Log source file path for failed MHTML conversion
            Console.WriteLine($"Failed to convert MHTML file '{sourcePath}': {ex.Message}");
        }
    }
}