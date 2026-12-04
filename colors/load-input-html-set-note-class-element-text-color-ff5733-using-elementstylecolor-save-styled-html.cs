// Load input.html, set element with class note text color #FF5733 using HTMLElement.Style.Color, save styled.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div class=\"note\">Sample note</div></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var elements = document.GetElementsByClassName("note");
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.Color = "#FF5733";
                }
            }

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}