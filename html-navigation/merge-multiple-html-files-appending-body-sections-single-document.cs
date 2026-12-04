// Merge multiple HTML files by appending their body sections into a single document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML files (create minimal files if they don't exist)
            string[] inputFiles = new string[]
            {
                "input1.html",
                "input2.html"
            };

            // Ensure sample input files exist
            if (!File.Exists(inputFiles[0]))
            {
                File.WriteAllText(inputFiles[0], "<html><body><h1>First Document</h1><p>Content of first file.</p></body></html>");
            }
            if (!File.Exists(inputFiles[1]))
            {
                File.WriteAllText(inputFiles[1], "<html><body><h1>Second Document</h1><p>Content of second file.</p></body></html>");
            }

            // Create the merged document
            using (Aspose.Html.HTMLDocument mergedDocument = new Aspose.Html.HTMLDocument())
            {
                foreach (string filePath in inputFiles)
                {
                    if (!File.Exists(filePath))
                        continue;

                    using (Aspose.Html.HTMLDocument sourceDocument = new Aspose.Html.HTMLDocument(filePath))
                    {
                        // Create a container div and copy the source body content
                        Aspose.Html.HTMLElement container = (Aspose.Html.HTMLElement)mergedDocument.CreateElement("div");
                        container.InnerHTML = sourceDocument.Body != null ? sourceDocument.Body.InnerHTML : string.Empty;

                        // Append the container to the merged document's body
                        mergedDocument.Body.AppendChild(container);
                    }
                }

                // Save the merged result
                string outputPath = "merged.html";
                mergedDocument.Save(outputPath);
                Console.WriteLine($"Merged HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}