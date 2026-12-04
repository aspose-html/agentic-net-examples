// Convert MHTML to XPS with PageSetup size Letter, margins 1 cm, and BackgroundColor white, then save.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.mhtml";
            string savePath = "output.xps";

            using (Stream stream = File.OpenRead(documentPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5f),
                        Aspose.Html.Drawing.Length.FromInches(11f)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromCentimeters(1),
                        Aspose.Html.Drawing.Length.FromCentimeters(1),
                        Aspose.Html.Drawing.Length.FromCentimeters(1),
                        Aspose.Html.Drawing.Length.FromCentimeters(1)));

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, savePath);
                Console.WriteLine("Conversion completed successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}