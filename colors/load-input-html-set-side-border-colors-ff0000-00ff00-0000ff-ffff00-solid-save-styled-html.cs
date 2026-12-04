// Load input.html, set side border colors #FF0000 #00FF00 #0000FF #FFFF00 via style attribute, ensure border style solid, save styled.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body>Hello World</body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length == 0)
            {
                throw new InvalidOperationException("No <body> element found in the document.");
            }
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

            // Set border style and side colors
            body.Style.BorderStyle = "solid";
            body.Style.BorderTopColor = "#FF0000";
            body.Style.BorderRightColor = "#00FF00";
            body.Style.BorderBottomColor = "#0000FF";
            body.Style.BorderLeftColor = "#FFFF00";

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}