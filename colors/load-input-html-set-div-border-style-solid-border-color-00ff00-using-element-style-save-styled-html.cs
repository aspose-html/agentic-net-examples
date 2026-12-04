// Load input.html, set div border style solid and border color #00FF00 using HTMLElement.Style, save styled.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("input.html");
            var divs = document.GetElementsByTagName("div");
            if (divs.Length > 0)
            {
                var div = (Aspose.Html.HTMLElement)divs[0];
                div.Style.BorderStyle = "solid";
                div.Style.BorderColor = "#00FF00";
            }
            document.Save("styled.html");
            Console.WriteLine("Styled HTML saved to styled.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}