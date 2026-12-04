// Load HTML, set inline font-weight:bold on first strong element, then save document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>Example with <strong>text</strong> inside.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.HTMLElement strong = (Aspose.Html.HTMLElement)document.GetElementsByTagName("strong")[0];
            strong.Style.FontWeight = "bold";

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}