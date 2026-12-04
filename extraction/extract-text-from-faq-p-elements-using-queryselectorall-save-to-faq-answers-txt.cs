// Extract text from ".faq p" elements using document.QuerySelectorAll('.faq p') and save to faq_answers.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class='faq'><p>Answer 1</p><p>Answer 2</p></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var nodes = document.QuerySelectorAll(".faq p");
            var lines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    lines.Add(element.InnerHTML);
                }
            }
            System.IO.File.WriteAllText("faq_answers.txt", string.Join(System.Environment.NewLine, lines));
            System.Console.WriteLine("FAQ answers extracted to faq_answers.txt");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}