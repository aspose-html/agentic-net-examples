// Load input.html, set first table cell border style solid and border color hsla(240,100%,50%,0.7), save styled.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><table><tr><td>Cell</td></tr></table></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element cell = document.QuerySelector("table td");
            if (cell != null)
            {
                cell.SetAttribute("style", "border: solid hsla(240,100%,50%,0.7);");
            }

            document.Save(outputPath);
            System.Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}