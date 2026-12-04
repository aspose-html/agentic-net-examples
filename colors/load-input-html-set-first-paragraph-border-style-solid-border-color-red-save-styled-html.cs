// Load input.html, set first paragraph border style solid and border color red, save styled.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><p>Sample paragraph.</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length > 0)
            {
                var firstPara = paragraphs[0] as Aspose.Html.HTMLElement;
                if (firstPara != null)
                {
                    firstPara.Style.BorderStyle = "solid";
                    firstPara.Style.BorderColor = "red";
                }
            }

            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}