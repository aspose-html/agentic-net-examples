// Split the document into chapters based on level‑2 headings and save each as a separate file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputChapters";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            // Create a minimal sample HTML file if none exist
            string[] existingFiles = Directory.GetFiles(inputFolder, "*.html");
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                string sampleContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h2>Chapter One</h2>
<p>Content of chapter one.</p>
<h2>Chapter Two</h2>
<p>Content of chapter two.</p>
<h2>Chapter Three</h2>
<p>Content of chapter three.</p>
</body>
</html>";
                File.WriteAllText(samplePath, sampleContent);
            }

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                var headings = document.QuerySelectorAll("h2");

                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];

                    // Create a new empty document
                    Aspose.Html.HTMLDocument chapterDoc = new Aspose.Html.HTMLDocument("<!DOCTYPE html><html><head></head><body></body></html>", "about:blank");

                    // Clone heading and add to new document
                    Aspose.Html.Dom.Node clonedNode = element.CloneNode(true);
                    chapterDoc.Body.AppendChild(clonedNode);

                    // Append following siblings until next h2 or end
                    Aspose.Html.Dom.Node sibling = element.NextSibling;
                    while (sibling != null &&
                           !(sibling is Aspose.Html.HTMLElement && ((Aspose.Html.HTMLElement)sibling).TagName.Equals("h2", StringComparison.OrdinalIgnoreCase)))
                    {
                        Aspose.Html.Dom.Node clonedSibling = sibling.CloneNode(true);
                        chapterDoc.Body.AppendChild(clonedSibling);
                        sibling = sibling.NextSibling;
                    }

                    // Build a safe file name from heading text
                    string safeTitle = element.TextContent;
                    foreach (char c in Path.GetInvalidFileNameChars())
                    {
                        safeTitle = safeTitle.Replace(c, '_');
                    }
                    safeTitle = safeTitle.Replace(' ', '_');

                    string fileName = $"Chapter_{i + 1}_{safeTitle}.html";
                    string outputPath = Path.Combine(outputFolder, fileName);

                    chapterDoc.Save(outputPath);
                    Console.WriteLine($"Saved chapter {i + 1} to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}