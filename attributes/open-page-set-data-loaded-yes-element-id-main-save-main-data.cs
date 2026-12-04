// Open page.html, set data-loaded='yes' on element id 'main', and save main_data.html.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "main_data.html";

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element element = document.QuerySelector("#main");
            if (element != null)
            {
                element.SetAttribute("data-loaded", "yes");
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}