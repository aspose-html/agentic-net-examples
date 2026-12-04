// Create a Uri object for the target URL.

class Program
{
    static void Main()
    {
        try
        {
            Aspose.Html.Url targetUrl = new Aspose.Html.Url("https://example.com");
            System.Console.WriteLine("Created URL: " + targetUrl.Href);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}