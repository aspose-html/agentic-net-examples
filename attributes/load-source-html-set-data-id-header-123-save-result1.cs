// Load source.html, set 'data-id' attribute on element with ID 'header' to '123', and save as result1.html.

public class Program
{
    public static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            var element = document.GetElementById("header");
            if (element != null)
            {
                element.SetAttribute("data-id", "123");
            }
            document.Save("result1.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}