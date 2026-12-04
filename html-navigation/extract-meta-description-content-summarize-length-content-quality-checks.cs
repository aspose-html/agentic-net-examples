// Extract all meta description content and summarize its length for content quality checks.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"This is a sample description for testing.\"><meta name=\"keywords\" content=\"sample, test\"><title>Test</title></head><body><p>Hello World</p></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection metas = document.GetElementsByTagName("meta");
                System.Collections.Generic.List<string> descriptions = new System.Collections.Generic.List<string>();
                for (int i = 0; i < metas.Length; i++)
                {
                    Aspose.Html.HTMLElement meta = metas[i] as Aspose.Html.HTMLElement;
                    if (meta != null)
                    {
                        string name = meta.GetAttribute("name");
                        if (!string.IsNullOrEmpty(name) && name.Equals("description", StringComparison.OrdinalIgnoreCase))
                        {
                            string content = meta.GetAttribute("content");
                            if (!string.IsNullOrEmpty(content))
                            {
                                descriptions.Add(content);
                            }
                        }
                    }
                }

                if (descriptions.Count == 0)
                {
                    Console.WriteLine("No meta description found.");
                }
                else
                {
                    foreach (string desc in descriptions)
                    {
                        Console.WriteLine("Description: " + desc);
                        Console.WriteLine("Length: " + desc.Length);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}