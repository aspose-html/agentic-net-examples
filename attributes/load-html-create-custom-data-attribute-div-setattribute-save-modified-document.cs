// Load HTML, create a custom data attribute on a div using SetAttribute, then save the modified document.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div id='myDiv'>Hello</div></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var divElements = document.GetElementsByTagName("div");
                foreach (Aspose.Html.Dom.Element element in divElements)
                {
                    element.SetAttribute("data-custom", "myValue");
                }
                document.Save("output.html");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}