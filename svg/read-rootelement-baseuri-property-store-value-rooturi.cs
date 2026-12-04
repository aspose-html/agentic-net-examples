// Read the RootElement BaseURI property and store the value in rooturi.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "https://example.com/"))
            {
                Aspose.Html.Dom.Element rootElement = document.DocumentElement;
                string baseUri = rootElement.BaseURI;
                System.IO.File.WriteAllText("rooturi.txt", baseUri);
                Console.WriteLine("Root element BaseURI saved to rooturi.txt");
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}