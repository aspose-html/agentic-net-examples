// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), cast each match to HTMLElement and set Style.BackgroundColor to orange, and save to style_square2_orange.html.

public class Program
{
    public static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "orange";
            }
            document.Save("style_square2_orange.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}