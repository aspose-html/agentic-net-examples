// Load HTML, set inline padding 10px on all section elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><section>First</section><section>Second</section></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection sections = document.GetElementsByTagName("section");
            for (int i = 0; i < sections.Length; i++)
            {
                Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)sections[i];
                section.SetAttribute("style", "padding:10px;");
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}