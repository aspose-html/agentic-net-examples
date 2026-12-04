// Load report.html, select first table via 'table', set border attribute to '1', and save bordered.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "report.html";
            string outputPath = "bordered.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><table><tr><td>Sample</td></tr></table></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element table = document.QuerySelector("table");
            if (table != null)
            {
                table.SetAttribute("border", "1");
            }

            document.Save(outputPath);
            System.Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}