// Add a script element with inline JavaScript using CreateElement and save as script_inline.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;
            var script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.InnerHTML = "alert('Hello, inline script!');";
            body.AppendChild(script);
            string outputPath = "script_inline.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}