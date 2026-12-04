// Load source.html, replace InnerHTML of element with ID 'content' with '<p>Updated paragraph.</p>', and save as result6.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            var element = document.GetElementById("content");
            var htmlElement = element as Aspose.Html.HTMLElement;
            if (htmlElement != null)
            {
                htmlElement.InnerHTML = "<p>Updated paragraph.</p>";
            }
            document.Save("result6.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}