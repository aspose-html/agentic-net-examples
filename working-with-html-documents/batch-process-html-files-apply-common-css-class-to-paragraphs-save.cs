// Batch process a list of HTML files, apply a common CSS class to all paragraphs, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";

            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            string[] htmlFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
            if (htmlFiles.Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                System.IO.File.WriteAllText(samplePath, "<html><body><p>Sample paragraph.</p></body></html>");
                htmlFiles = new string[] { samplePath };
            }

            foreach (string htmlPath in htmlFiles)
            {
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                Aspose.Html.Collections.NodeList paragraphs = document.QuerySelectorAll("p");
                foreach (Aspose.Html.HTMLElement paragraph in paragraphs)
                {
                    paragraph.SetAttribute("class", "myClass");
                }

                string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileName(htmlPath));
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}