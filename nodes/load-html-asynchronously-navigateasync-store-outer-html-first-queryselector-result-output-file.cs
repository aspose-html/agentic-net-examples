// Load HTML asynchronously with NavigateAsync(string, CancellationToken) and store the outer HTML of the first QuerySelector result in an output file.

using System;
using System.IO;
using System.Threading;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello, Aspose!</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Create HTML document
            using (HTMLDocument document = new HTMLDocument())
            {
                // Load the HTML file asynchronously
                document.NavigateAsync(new Uri(Path.GetFullPath(inputPath)).AbsoluteUri, CancellationToken.None)
                        .GetAwaiter()
                        .GetResult();

                // Query the first <p> element
                var element = document.QuerySelector("p") as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string outerHtml = element.OuterHTML;
                    string outputPath = "output.html";
                    File.WriteAllText(outputPath, outerHtml);
                    Console.WriteLine($"Outer HTML saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No element matched the selector.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}