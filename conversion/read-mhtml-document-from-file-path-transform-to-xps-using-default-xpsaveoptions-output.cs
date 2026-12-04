// Read an MHTML document from a file path and transform it into XPS using default XpsSaveOptions, producing output.xps.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string documentPath = "input.mhtml";
                string outputPath = "output.xps";

                var options = new Aspose.Html.Saving.XpsSaveOptions();

                using (var stream = new System.IO.FileStream(documentPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}