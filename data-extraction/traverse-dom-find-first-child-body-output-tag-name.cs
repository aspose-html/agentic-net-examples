// Traverse the DOM to find the first child element of the body and output its tag name.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div>Content</div><p>Paragraph</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Dom.Element body = document.Body;
            Aspose.Html.Dom.Element firstChild = body.FirstElementChild;
            if (firstChild != null)
            {
                Console.WriteLine(firstChild.TagName);
            }
            else
            {
                Console.WriteLine("No child element found in body.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}