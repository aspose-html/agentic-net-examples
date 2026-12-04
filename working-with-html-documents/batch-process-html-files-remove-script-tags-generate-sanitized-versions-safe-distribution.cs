// Batch process HTML files, remove all script tags, and generate sanitized versions for safe distribution.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "SanitizedHtml";
            Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    var scripts = document.GetElementsByTagName("script");
                    for (int i = scripts.Length - 1; i >= 0; i--)
                    {
                        var script = scripts[i];
                        if (script.ParentNode != null)
                        {
                            script.ParentNode.RemoveChild(script);
                        }
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + "_sanitized.html");
                    document.Save(outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}