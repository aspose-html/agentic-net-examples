// Load multiple HTML files asynchronously, wait for all callbacks, and merge their bodies into one document.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            string[] inputFiles = new string[] { "input1.html", "input2.html" };
            string outputPath = "merged.html";

            // Create minimal sample files if they do not exist
            foreach (var file in inputFiles)
            {
                if (!File.Exists(file))
                {
                    File.WriteAllText(file, $"<html><body><p>Content of {Path.GetFileName(file)}</p></body></html>");
                }
            }

            // Load all documents asynchronously
            var loadTasks = new Task<Aspose.Html.HTMLDocument>[inputFiles.Length];
            for (int i = 0; i < inputFiles.Length; i++)
            {
                string path = inputFiles[i];
                loadTasks[i] = Task.Run(() => new Aspose.Html.HTMLDocument(path));
            }

            Aspose.Html.HTMLDocument[] sourceDocs = await Task.WhenAll(loadTasks);

            using (Aspose.Html.HTMLDocument mergedDocument = new Aspose.Html.HTMLDocument())
            {
                foreach (var sourceDocument in sourceDocs)
                {
                    using (sourceDocument)
                    {
                        Aspose.Html.HTMLElement container = (Aspose.Html.HTMLElement)mergedDocument.CreateElement("div");
                        container.InnerHTML = sourceDocument.Body != null ? sourceDocument.Body.InnerHTML : string.Empty;
                        mergedDocument.Body.AppendChild(container);
                    }
                }

                mergedDocument.Save(outputPath);
            }

            Console.WriteLine($"Merged document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}