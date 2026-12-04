// Create a helper that validates output file path accessibility before invoking MHTML conversion to avoid I/O errors.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content and base URI
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";

            // Desired output MHTML file path
            string outputPath = "output.mhtml";

            // Validate output path accessibility
            ValidateOutputPath(outputPath);

            // Set up MHTML save options
            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine("MHTML conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ValidateOutputPath(string path)
    {
        // Determine directory (use current directory if none specified)
        string directory = System.IO.Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(directory))
        {
            directory = System.IO.Directory.GetCurrentDirectory();
        }

        // Ensure directory exists
        System.IO.Directory.CreateDirectory(directory);

        // Attempt to create (or overwrite) the file to verify write access
        string fullPath = System.IO.Path.Combine(directory, System.IO.Path.GetFileName(path));
        using (FileStream fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            // No need to write anything; just opening the stream validates access
        }

        // Delete the test file if it already existed before conversion
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}