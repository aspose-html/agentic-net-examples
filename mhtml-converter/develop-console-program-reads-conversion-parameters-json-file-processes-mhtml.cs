// Develop a console program that reads conversion parameters from a JSON file and processes MHTML accordingly.

using System;
using System.IO;
using System.Text.Json;

namespace AsposeHtmlMhtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                const string jsonPath = "conversionParams.json";

                // Ensure a sample JSON file exists if not present
                if (!File.Exists(jsonPath))
                {
                    var sample = new
                    {
                        SourceHtml = "sample.html",
                        OutputMhtml = "result.mhtml"
                    };
                    File.WriteAllText(jsonPath, JsonSerializer.Serialize(sample, new JsonSerializerOptions { WriteIndented = true }));
                    // Create a minimal sample HTML file
                    File.WriteAllText(sample.SourceHtml, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
                }

                // Read conversion parameters from JSON
                string jsonContent = File.ReadAllText(jsonPath);
                var parameters = JsonSerializer.Deserialize<ConversionParams>(jsonContent);
                if (parameters == null || string.IsNullOrWhiteSpace(parameters.SourceHtml) || string.IsNullOrWhiteSpace(parameters.OutputMhtml))
                {
                    Console.WriteLine("Invalid conversion parameters.");
                    return;
                }

                // Perform HTML to MHTML conversion
                var mhtmlOptions = new Aspose.Html.Saving.MHTMLSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(parameters.SourceHtml, mhtmlOptions, parameters.OutputMhtml);

                Console.WriteLine($"Conversion completed. MHTML saved to: {parameters.OutputMhtml}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private class ConversionParams
        {
            public string SourceHtml { get; set; }
            public string OutputMhtml { get; set; }
        }
    }
}