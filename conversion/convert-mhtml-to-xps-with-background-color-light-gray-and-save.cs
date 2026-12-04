// Convert MHTML to XPS with BackgroundColor set to light gray, then save.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputFile = "sample.mhtml";
            if (!File.Exists(inputFile))
            {
                File.WriteAllText(inputFile, "From: <test@example.com>\nSubject: Test\n\n<html><body><p>Hello World</p></body></html>");
            }

            string outputDir = Directory.GetCurrentDirectory();
            string outputFile = Path.Combine(outputDir, "output.xps");

            using (FileStream stream = File.OpenRead(inputFile))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = Color.LightGray;
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.3f),
                        Aspose.Html.Drawing.Length.FromInches(5.8f)),
                    new Aspose.Html.Drawing.Margin());

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputFile);
            }

            Console.WriteLine("Conversion completed. Output saved to: " + outputFile);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}