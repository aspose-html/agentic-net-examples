// Insert a line break within a long heading text to improve readability on narrow screens.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Create heading with a line break
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            var part1 = doc.CreateTextNode("This is a very long heading that");
            var br = (Aspose.Html.HTMLElement)doc.CreateElement("br");
            var part2 = doc.CreateTextNode("needs a line break for readability.");

            h1.AppendChild(part1);
            h1.AppendChild(br);
            h1.AppendChild(part2);

            // Add a paragraph below the heading
            var p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            var pText = doc.CreateTextNode("Sample paragraph below the heading.");
            p.AppendChild(pText);

            body.AppendChild(h1);
            body.AppendChild(p);

            doc.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}