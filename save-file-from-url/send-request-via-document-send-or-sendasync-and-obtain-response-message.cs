// Send the request via Document.Send (or SendAsync) and obtain a ResponseMessage.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

            byte[] contentBytes = response.Content.ReadAsByteArray();
            string content = System.Text.Encoding.UTF8.GetString(contentBytes);

            System.Console.WriteLine("Response length: " + contentBytes.Length);
            System.Console.WriteLine("Content preview: " + (content.Length > 200 ? content.Substring(0, 200) : content));
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}