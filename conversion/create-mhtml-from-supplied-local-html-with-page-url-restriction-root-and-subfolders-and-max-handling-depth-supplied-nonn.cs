// Create MHTML from supplied local HTML with ResourceHandlingOptions.PageUrlRestriction set to RootAndSubFolders and MaxHandlingDepth set to a supplied nonnegative depth.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.mhtml";
            int maxDepth = 2; // supplied non‑negative depth

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>"
                );
            }

            // Configure MHTML save options
            var options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.RootAndSubFolders;
            options.ResourceHandlingOptions.MaxHandlingDepth = maxDepth;

            // Convert HTML to MHTML
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine("MHTML file created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}