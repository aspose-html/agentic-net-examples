// Remove a script element identified by src attribute using RemoveChild and save the cleaned document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input file
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""keep-me.js""></script>
    <script src=""remove-me.js""></script>
</head>
<body>
    <p>Hello World!</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all script elements
            Aspose.Html.Collections.HTMLCollection scripts = document.GetElementsByTagName("script");

            // Iterate safely and remove scripts with specific src
            for (int i = scripts.Length - 1; i >= 0; i--)
            {
                var node = scripts[i];
                var scriptElement = node as Aspose.Html.HTMLScriptElement;
                if (scriptElement != null)
                {
                    string src = scriptElement.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src) && src == "remove-me.js")
                    {
                        if (scriptElement.ParentNode != null)
                        {
                            scriptElement.ParentNode.RemoveChild(scriptElement);
                        }
                    }
                }
            }

            // Save cleaned document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}