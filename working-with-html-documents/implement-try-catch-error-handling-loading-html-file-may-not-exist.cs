// Implement try‑catch error handling when loading an HTML file that may not exist.

using System;

public sealed class Program
{
    public static void Main()
    {
        try
        {
            string url = "file:///nonexistent.html";
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            request.Timeout = System.TimeSpan.FromSeconds(10);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request);
            string html = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
            Console.WriteLine(html);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("not found"))
            {
                Console.WriteLine("HTML file not found.");
            }
            else
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}