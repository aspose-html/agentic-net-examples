// Retrieve contrast ratio values for specific foreground and background colors and log any failures.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define sample foreground/background color pairs
            var colorPairs = new System.Tuple<System.Drawing.Color, System.Drawing.Color>[]
            {
                new System.Tuple<System.Drawing.Color, System.Drawing.Color>(System.Drawing.Color.Black, System.Drawing.Color.White),
                new System.Tuple<System.Drawing.Color, System.Drawing.Color>(System.Drawing.Color.Gray, System.Drawing.Color.White),
                new System.Tuple<System.Drawing.Color, System.Drawing.Color>(System.Drawing.Color.Red, System.Drawing.Color.Blue),
                new System.Tuple<System.Drawing.Color, System.Drawing.Color>(System.Drawing.Color.FromArgb(255, 120, 120, 120), System.Drawing.Color.FromArgb(255, 200, 200, 200))
            };

            foreach (var pair in colorPairs)
            {
                double ratio = ComputeContrastRatio(pair.Item1, pair.Item2);
                System.Console.WriteLine($"Foreground: {pair.Item1.Name}, Background: {pair.Item2.Name}, Contrast Ratio: {ratio:F2}:1");
                if (ratio < 4.5)
                {
                    System.Console.WriteLine("  -> Failure: Contrast ratio is below the recommended minimum of 4.5:1");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    // Computes the WCAG contrast ratio between two colors
    static double ComputeContrastRatio(System.Drawing.Color fore, System.Drawing.Color back)
    {
        double lum1 = RelativeLuminance(fore);
        double lum2 = RelativeLuminance(back);
        double L1 = System.Math.Max(lum1, lum2);
        double L2 = System.Math.Min(lum1, lum2);
        return (L1 + 0.05) / (L2 + 0.05);
    }

    // Calculates relative luminance per WCAG definition
    static double RelativeLuminance(System.Drawing.Color color)
    {
        double R = Linearize(color.R / 255.0);
        double G = Linearize(color.G / 255.0);
        double B = Linearize(color.B / 255.0);
        return 0.2126 * R + 0.7152 * G + 0.0722 * B;
    }

    static double Linearize(double channel)
    {
        return (channel <= 0.03928) ? channel / 12.92 : System.Math.Pow((channel + 0.055) / 1.055, 2.4);
    }
}