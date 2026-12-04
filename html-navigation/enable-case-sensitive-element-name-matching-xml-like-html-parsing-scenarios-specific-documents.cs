// Enable case‑sensitive element name matching for XML‑like HTML parsing scenarios when processing specific documents.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<Root><Child>Value</Child></Root>";
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            loadOptions.NamesAreCaseSensitive = true;

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(htmlContent, "about:blank", null, loadOptions);
            using (document)
            {
                Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("Child");
                for (int i = 0; i < elements.Length; i++)
                {
                    Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                    Console.WriteLine(element.TagName);
                }
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}