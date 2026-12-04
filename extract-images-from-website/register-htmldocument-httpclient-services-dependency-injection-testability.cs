// Register HtmlDocument and HttpClient services via dependency injection for testability.

using System;
using System.Net.Http;

class Program
{
    static string LoadHtml()
    {
        return "<html><body><h1>Hello, Aspose!</h1></body></html>";
    }

    static Aspose.Html.HTMLDocument CreateDocument(string htmlContent, string baseUrl)
    {
        return new Aspose.Html.HTMLDocument(htmlContent, baseUrl);
    }

    static void Main()
    {
        try
        {
            var document = CreateDocument(LoadHtml(), "about:blank");
            using (document)
            {
                string outerHtml = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
                Console.WriteLine("Outer HTML:");
                Console.WriteLine(outerHtml);
            }

            var httpClient = new HttpClient();
            Console.WriteLine("HttpClient BaseAddress: " + (httpClient.BaseAddress?.ToString() ?? "null"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}