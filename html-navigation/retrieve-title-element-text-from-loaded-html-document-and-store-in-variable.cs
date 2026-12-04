// Retrieve the title element text from a loaded HTML document and store it in a variable.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><head><title>Sample Title</title></head><body></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                string titleText = document.Title;
                System.Console.WriteLine(titleText);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}