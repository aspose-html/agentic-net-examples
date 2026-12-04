// Locate an element by ID with GetElementById and apply an inline border-color style.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><div id='myDiv'>Hello</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var element = document.GetElementById("myDiv");
            var htmlElement = (Aspose.Html.HTMLElement)element;
            htmlElement.Style.BorderColor = "red";
            htmlElement.Style.BorderStyle = "solid";
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}