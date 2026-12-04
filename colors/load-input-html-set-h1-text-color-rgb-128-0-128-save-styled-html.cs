// Load input.html, set h1 element text color rgb(128,0,128) via HTMLElement.Style.Color, save styled.html.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var h1Elements = document.GetElementsByTagName("h1");
            if (h1Elements.Length > 0)
            {
                var h1 = h1Elements[0] as Aspose.Html.HTMLElement;
                if (h1 != null)
                {
                    h1.Style.Color = "rgb(128,0,128)";
                }
            }

            document.Save(outputPath);
            System.Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}