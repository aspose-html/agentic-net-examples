// Load MHTML via File.OpenRead, set XpsSaveOptions PageSetup 1 cm margins and BackgroundColor teal, then convert to XPS and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "input";
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(inputDir);
            System.IO.Directory.CreateDirectory(outputDir);
            string inputPath = System.IO.Path.Combine(inputDir, "sample.mhtml");
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><h1>Hello MHTML</h1></body></html>");
            }
            string outputPath = System.IO.Path.Combine(outputDir, "result.xps");
            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Teal;
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromInches(8.27f),
                    Aspose.Html.Drawing.Unit.FromInches(11.69f));
                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Unit.FromCentimeters(1));
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
                options.PageSetup.AnyPage = page;
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }
            Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}