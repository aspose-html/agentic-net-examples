// Load HTML content from a URL stream while specifying a custom user‑agent header for the request.

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            var document = new Aspose.Html.HTMLDocument(url);
            System.Console.WriteLine("Document loaded. Title: " + document.Title);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}