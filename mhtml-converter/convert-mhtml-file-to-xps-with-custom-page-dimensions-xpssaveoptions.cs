// Convert an MHTML file to XPS format while specifying custom page dimensions in XpsSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input MHTML file path (ensure the file exists at this location)
            string inputPath = "input.mhtml";
            // Output XPS file path
            string outputPath = "output.xps";

            // Open the source MHTML file as a read stream
            using (FileStream mhtmlStream = File.OpenRead(inputPath))
            {
                // Create XPS save options
                var options = new Aspose.Html.Saving.XpsSaveOptions();

                // Set custom page size (8.3 inches width x 5.8 inches height)
                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.3f),
                    Aspose.Html.Drawing.Length.FromInches(5.8f));
                var page = new Aspose.Html.Drawing.Page(pageSize);
                options.PageSetup.AnyPage = page;

                // Set background color (example: LightGray)
                options.BackgroundColor = System.Drawing.Color.LightGray;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}