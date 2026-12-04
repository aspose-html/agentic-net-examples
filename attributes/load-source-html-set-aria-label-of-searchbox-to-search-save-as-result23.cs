// Load source.html, set 'aria-label' attribute of element with ID 'searchBox' to 'Search', and save as result23.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result23.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element element = document.GetElementById("searchBox");
            if (element != null)
            {
                element.SetAttribute("aria-label", "Search");
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}