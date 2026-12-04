// While saving supplied local HTML, use a custom ResourceHandler that converts external script references into inline script blocks during save.

using System;
using System.IO;
using Aspose.Html.Saving.ResourceHandlers;

class InlineScriptHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly Aspose.Html.HTMLDocument _document;

    public InlineScriptHandler(Aspose.Html.HTMLDocument document)
    {
        _document = document;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Check if the resource is a JavaScript file
        string type = resource.MimeType.Type;
        string subType = resource.MimeType.SubType;
        bool isJs = (type == "application" && subType == "javascript") ||
                    (type == "text" && subType == "javascript");

        if (!isJs)
            return;

        // Read the script content into a string
        using (MemoryStream ms = new MemoryStream())
        {
            resource.Save(ms, context);
            ms.Position = 0;
            string scriptContent = new StreamReader(ms).ReadToEnd();

            // Find the <script> element that references this resource
            Aspose.Html.Collections.HTMLCollection scripts = _document.GetElementsByTagName("script");
            for (int i = 0; i < scripts.Length; i++)
            {
                Aspose.Html.HTMLElement scriptElem = scripts[i] as Aspose.Html.HTMLElement;
                if (scriptElem != null && scriptElem.HasAttribute("src"))
                {
                    string src = scriptElem.GetAttribute("src");
                    if (src == resource.OriginalReference)
                    {
                        scriptElem.RemoveAttribute("src");
                        scriptElem.InnerHTML = scriptContent;
                        break;
                    }
                }
            }
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and external script files
            string htmlPath = "sample.html";
            string scriptPath = "script.js";
            string outputPath = "output.html";

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
                    "<!DOCTYPE html>\n<html>\n<head>\n<script src=\"script.js\"></script>\n</head>\n<body>\n<p>Hello, World!</p>\n</body>\n</html>");
            }

            if (!File.Exists(scriptPath))
            {
                File.WriteAllText(scriptPath, "console.log('External script executed');");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create and attach the custom resource handler
            InlineScriptHandler handler = new InlineScriptHandler(document);

            // Save the document using the handler (overwrites the original file)
            document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            // Copy the result to the desired output file
            File.Copy(htmlPath, outputPath, true);

            Console.WriteLine($"Document saved to '{outputPath}' with external scripts inlined.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}