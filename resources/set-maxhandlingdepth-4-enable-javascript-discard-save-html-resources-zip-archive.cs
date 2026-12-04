// Set MaxHandlingDepth to 4, enable JavaScript handling to Discard, and save HTML with resources to a ZIP archive.

public class Program
{
    public static void Main()
    {
        try
        {
            // Input HTML file path
            string inputHtmlPath = "sample.html";

            // Output directory for HTML and its resources
            string outputDirectory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HTMLWithResources");
            System.IO.Directory.CreateDirectory(outputDirectory);
            string outputHtmlPath = System.IO.Path.Combine(outputDirectory, "output.html");

            // Destination ZIP archive path
            string zipPath = "output.zip";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><script>console.log('test');</script></body></html>";
                System.IO.File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Create Aspose.HTML configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, configuration))
            {
                // Configure save options
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.ResourceHandlingOptions.MaxHandlingDepth = 4;
                options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Discard;

                // Save HTML with resources to the output directory
                document.Save(outputHtmlPath, options);
            }

            // Ensure any existing ZIP is removed
            if (System.IO.File.Exists(zipPath))
            {
                System.IO.File.Delete(zipPath);
            }

            // Create ZIP archive containing the HTML and its resources
            System.IO.Compression.ZipFile.CreateFromDirectory(outputDirectory, zipPath);

            System.Console.WriteLine("HTML saved with resources and zipped to: " + zipPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}