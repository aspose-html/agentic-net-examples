// Open page.html, add a script with inline variable and defer='true' to head, and save script_defer.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "script_defer.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];

            Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.TextContent = "var myVar = 42;";
            script.SetAttribute("defer", "true");

            head.AppendChild(script);

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}