// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute title to "Footer", and save to title_li_last_child_footer.html.

public class Program
{
    public static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            var nodes = document.QuerySelectorAll("li:last-child");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)nodes[i];
                element.SetAttribute("title", "Footer");
            }
            document.Save("title_li_last_child_footer.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}