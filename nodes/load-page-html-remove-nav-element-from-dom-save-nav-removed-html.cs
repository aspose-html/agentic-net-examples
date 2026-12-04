// Load page.html, remove element id 'nav' from DOM, and save nav_removed.html.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "nav_removed.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element navElement = document.GetElementById("nav");
            if (navElement != null && navElement.ParentNode != null)
            {
                navElement.ParentNode.RemoveChild(navElement);
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}