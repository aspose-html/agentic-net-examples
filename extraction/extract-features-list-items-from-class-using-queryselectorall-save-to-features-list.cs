// Extract list items inside elements of class "features" using document.QuerySelectorAll('.features li') and save to features_list.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div class='features'><ul><li>Feature 1</li><li>Feature 2</li><li>Feature 3</li></ul></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var nodes = document.QuerySelectorAll(".features li");

            using (var writer = new System.IO.StreamWriter("features_list.txt"))
            {
                for (int i = 0; i < nodes.Length; i++)
                {
                    var element = nodes[i] as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        writer.WriteLine(element.InnerHTML);
                    }
                }
            }

            Console.WriteLine("Extraction completed. Output saved to features_list.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}