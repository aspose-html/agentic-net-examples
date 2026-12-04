// Use file-path overload of ConvertTemplate to process a template extracted from a zip archive.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Paths
            string zipPath = "template.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "ExtractedTemplate");
            Directory.CreateDirectory(extractDir);

            // Extract template file from zip
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("template.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate extracted HTML template
            string htmlPath = Directory.GetFiles(extractDir, "template.html", SearchOption.AllDirectories)[0];

            // Load source HTML document
            Configuration configuration = new Configuration();
            using (HTMLDocument document = new HTMLDocument(htmlPath, configuration))
            {
                // Load template data
                string templateDataPath = "data.json";
                TemplateData templateData = new TemplateData(templateDataPath);

                // Template load options
                TemplateLoadOptions options = new TemplateLoadOptions();

                // Convert template (returns a new HTMLDocument)
                HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

                // Save the result
                string resultPath = "result.html";
                resultDocument.Save(resultPath);
                resultDocument.Dispose();
                Console.WriteLine($"Template conversion completed. Result saved to: {resultPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}