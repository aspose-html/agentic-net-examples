// Configure a timeout for the RequestMessage to avoid hanging.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a request with a timeout to avoid hanging
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
            request.Timeout = System.TimeSpan.FromSeconds(10);

            try
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request))
                {
                    string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                    System.Console.WriteLine(html);
                }
            }
            catch (System.TimeoutException)
            {
                System.Console.WriteLine("The request timed out.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}