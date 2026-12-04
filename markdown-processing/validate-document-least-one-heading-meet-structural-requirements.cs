// Validate that the document contains at least one heading to meet structural requirements.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><p>Sample paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            if (headings != null && headings.Length > 0)
            {
                System.Console.WriteLine("Document contains at least one heading.");
            }
            else
            {
                System.Console.WriteLine("Document does not contain any headings.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}