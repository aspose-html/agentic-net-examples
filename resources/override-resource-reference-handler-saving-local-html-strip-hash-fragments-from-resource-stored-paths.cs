// While saving supplied local HTML, override HandleResourceReference to strip any hash fragments from resource stored paths in the saved document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string sourcePath = "sample.html";
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image.png#hash\" /></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Output folder for resources and main document
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Set save options (optional)
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;

            // Save using custom resource handler that strips hash fragments
            HashStripResourceHandler handler = new HashStripResourceHandler(outputFolder);
            document.Save(handler, options);

            // The main document is saved as "index.html" inside the output folder.
            // Move it to a deterministic output path.
            string generatedMainPath = Path.Combine(outputFolder, "index.html");
            string finalOutputPath = Path.Combine(outputFolder, "output.html");
            if (File.Exists(generatedMainPath))
            {
                File.Copy(generatedMainPath, finalOutputPath, true);
                Console.WriteLine($"Document saved to: {finalOutputPath}");
            }
            else
            {
                Console.WriteLine("Main HTML document was not generated as expected.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom resource handler that saves resources and strips hash fragments from references
class HashStripResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public HashStripResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine reference without hash fragment
        string reference = resource.OriginalReference;
        int hashIdx = reference.IndexOf('#');
        if (hashIdx >= 0)
            reference = reference.Substring(0, hashIdx);

        // Use the file name part of the reference for saving
        string fileName = Path.GetFileName(reference);
        if (string.IsNullOrEmpty(fileName))
            fileName = "resource";

        string filePath = Path.Combine(_outputFolder, fileName);

        // Save the resource content to the file
        using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }

        // Set the output URL so that the saved document can reference it
        resource.OutputUrl = new Aspose.Html.Url(filePath);
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Get the default reference and strip any hash fragment
        string reference = resource.OriginalReference;
        int hashIdx = reference.IndexOf('#');
        if (hashIdx >= 0)
            reference = reference.Substring(0, hashIdx);
        return reference;
    }
}