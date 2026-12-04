// Load input.html, set element selected by QuerySelector .highlight border style solid and border color hsl(120,100%,50%), save styled.html.

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("input.html");
            var element = document.QuerySelector(".highlight");
            var htmlElement = (Aspose.Html.HTMLElement)element;
            htmlElement.Style.BorderStyle = "solid";
            htmlElement.Style.BorderColor = "hsl(120,100%,50%)";
            document.Save("styled.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}