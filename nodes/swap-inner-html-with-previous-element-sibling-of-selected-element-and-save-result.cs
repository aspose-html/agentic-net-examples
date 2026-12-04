// From a selected element, use PreviousElementSibling to swap inner HTML, then save the result.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div id=\"first\">First</div><div id=\"second\">Second</div></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            {
                using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
                {
                    Aspose.Html.Dom.Element element = document.QuerySelector("#second");
                    if (element != null)
                    {
                        Aspose.Html.HTMLElement current = element as Aspose.Html.HTMLElement;
                        Aspose.Html.HTMLElement previous = element.PreviousElementSibling as Aspose.Html.HTMLElement;
                        if (current != null && previous != null)
                        {
                            string temp = current.InnerHTML;
                            current.InnerHTML = previous.InnerHTML;
                            previous.InnerHTML = temp;
                        }
                    }

                    string outputPath = "output.html";
                    document.Save(outputPath);
                    Console.WriteLine("Saved modified HTML to " + outputPath);
                }
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}