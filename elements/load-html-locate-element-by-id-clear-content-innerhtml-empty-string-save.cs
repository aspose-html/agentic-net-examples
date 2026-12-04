// Load HTML, locate element by ID, clear its content by setting InnerHTML to empty string, then save.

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myElement\">Original Content</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element element = document.GetElementById("myElement");
            if (element != null)
            {
                Aspose.Html.HTMLElement htmlElement = element as Aspose.Html.HTMLElement;
                if (htmlElement != null)
                {
                    htmlElement.InnerHTML = "";
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}