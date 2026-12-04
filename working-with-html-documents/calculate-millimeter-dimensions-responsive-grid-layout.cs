// Use Unit.FromPixels to calculate millimeter dimensions for a responsive grid layout.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Predefined pixel values for a responsive grid layout
            double columnWidthPixels = 200;
            double rowHeightPixels = 100;

            // Convert pixel values to Length objects
            var columnLength = Aspose.Html.Drawing.Unit.FromPixels(columnWidthPixels);
            var rowLength = Aspose.Html.Drawing.Unit.FromPixels(rowHeightPixels);

            // Retrieve the values in millimeters
            double columnWidthMillimeters = columnLength.GetValue(Aspose.Html.Drawing.UnitType.Mm);
            double rowHeightMillimeters = rowLength.GetValue(Aspose.Html.Drawing.UnitType.Mm);

            // Output the results
            Console.WriteLine($"Column width: {columnWidthPixels}px = {columnWidthMillimeters:F2} mm");
            Console.WriteLine($"Row height: {rowHeightPixels}px = {rowHeightMillimeters:F2} mm");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}