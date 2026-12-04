// Save a modified HTMLDocument to a MemoryStream with UTF‑8 encoding for further processing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
            string baseUrl = "about:blank";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, baseUrl))
            {
                // Modify the document: add a new div element
                Aspose.Html.Dom.Element div = document.CreateElement("div");
                div.SetAttribute("id", "newDiv");
                div.TextContent = "Added content";
                document.Body.AppendChild(div);

                // Get the modified HTML as a string
                string modifiedHtml = document.DocumentElement.OuterHTML;

                // Encode the HTML to UTF-8 bytes and store in a MemoryStream
                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(modifiedHtml);
                System.IO.MemoryStream memoryStream = new System.IO.MemoryStream(utf8Bytes);
                memoryStream.Position = 0;

                // Example of further processing: read the stream back to a string and output
                using (System.IO.StreamReader reader = new System.IO.StreamReader(memoryStream, System.Text.Encoding.UTF8, true, 1024, true))
                {
                    string result = reader.ReadToEnd();
                    System.Console.WriteLine(result);
                }

                // Dispose the MemoryStream after use
                memoryStream.Dispose();
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}