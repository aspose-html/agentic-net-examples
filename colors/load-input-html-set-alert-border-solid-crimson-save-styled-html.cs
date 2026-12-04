// Load input.html, set element with class alert border style solid and border color crimson, save styled.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure the input file exists with minimal content
            const string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div class=\"alert\">Alert message</div></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with class 'alert'
            Aspose.Html.Dom.Element element = document.QuerySelector(".alert");
            if (element != null)
            {
                Aspose.Html.HTMLElement alert = (Aspose.Html.HTMLElement)element;
                alert.Style.BorderStyle = "solid";
                alert.Style.BorderColor = "crimson";
            }

            // Save the modified document
            const string outputPath = "styled.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}