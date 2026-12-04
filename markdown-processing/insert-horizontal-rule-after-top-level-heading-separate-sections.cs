// Insert a horizontal rule after every top‑level heading to visually separate sections.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";

            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                // Create a minimal sample HTML file
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<html><body><h1>Title 1</h1><p>Paragraph.</p><h1>Title 2</h1></body></html>");
            }

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                var headings = document.QuerySelectorAll("h1");

                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    Aspose.Html.HTMLElement hr = (Aspose.Html.HTMLElement)document.CreateElement("hr");
                    Aspose.Html.Dom.Node parent = heading.ParentNode;
                    parent.InsertBefore(hr, heading.NextSibling);
                }

                string outputPath = Path.Combine(outputFolder, Path.GetFileName(htmlPath));
                document.Save(outputPath);
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}