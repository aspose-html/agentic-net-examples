// Load multiple HTML documents concurrently using asynchronous methods and combine their body contents into one file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Sample input HTML file paths (adjust as needed)
            string[] paths = new string[]
            {
                "input1.html",
                "input2.html",
                "input3.html"
            };

            // Ensure sample files exist (minimal content)
            foreach (string p in paths)
            {
                if (!File.Exists(p))
                {
                    File.WriteAllText(p, $"<html><head><title>{Path.GetFileNameWithoutExtension(p)}</title></head><body><p>Content from {p}</p></body></html>");
                }
            }

            // Load documents concurrently
            List<Task<Aspose.Html.HTMLDocument>> loadTasks = new List<Task<Aspose.Html.HTMLDocument>>();
            foreach (string path in paths)
            {
                loadTasks.Add(Task.Run(() => new Aspose.Html.HTMLDocument(path)));
            }

            Aspose.Html.HTMLDocument[] sourceDocuments = await Task.WhenAll(loadTasks);

            // Create a new combined document
            using (Aspose.Html.HTMLDocument combinedDocument = new Aspose.Html.HTMLDocument())
            {
                // Ensure the combined document has <html>, <head>, and <body>
                combinedDocument.DocumentElement.InnerHTML = "<head></head><body></body>";

                Aspose.Html.HTMLElement combinedBody = (Aspose.Html.HTMLElement)combinedDocument.GetElementsByTagName("body")[0];

                // Append body contents from each source document
                foreach (Aspose.Html.HTMLDocument sourceDocument in sourceDocuments)
                {
                    Aspose.Html.HTMLElement sourceBody = (Aspose.Html.HTMLElement)sourceDocument.GetElementsByTagName("body")[0];
                    foreach (Aspose.Html.Dom.Node node in sourceBody.ChildNodes)
                    {
                        Aspose.Html.Dom.Node imported = combinedDocument.ImportNode(node, true);
                        combinedBody.AppendChild(imported);
                    }
                }

                // Save the combined result
                string outputPath = "combined.html";
                combinedDocument.Save(outputPath);
                Console.WriteLine($"Combined HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}