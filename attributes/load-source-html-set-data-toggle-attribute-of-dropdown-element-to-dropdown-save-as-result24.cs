// Load source.html, set 'data-toggle' attribute of element with class 'dropdown' to 'dropdown', and save as result24.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result24.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element element = document.QuerySelector(".dropdown");
            if (element != null)
            {
                element.SetAttribute("data-toggle", "dropdown");
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}