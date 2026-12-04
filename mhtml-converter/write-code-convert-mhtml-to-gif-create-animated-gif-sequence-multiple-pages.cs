// Write code to convert MHTML to GIF and then create an animated GIF sequence from multiple pages.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML files (replace with actual paths or ensure they exist)
            string[] mhtmlFiles = new string[]
            {
                "sample1.mhtml",
                "sample2.mhtml"
            };

            // Output directory
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Convert each MHTML to a GIF image
            List<string> gifFiles = new List<string>();
            foreach (string mhtmlPath in mhtmlFiles)
            {
                using (Stream stream = File.OpenRead(mhtmlPath))
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                    string gifPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(mhtmlPath) + ".gif");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, gifPath);
                    gifFiles.Add(gifPath);
                    Console.WriteLine($"Converted '{mhtmlPath}' to GIF '{gifPath}'.");
                }
            }

            // Create an animated GIF from the generated frames
            if (gifFiles.Count > 0)
            {
                string animatedPath = Path.Combine(outputDir, "animated.gif");
                using (Bitmap firstFrame = new Bitmap(gifFiles[0]))
                {
                    ImageCodecInfo gifEncoder = GetEncoder(ImageFormat.Gif);
                    EncoderParameters encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(Encoder.SaveFlag, (long)EncoderValue.MultiFrame);
                    firstFrame.Save(animatedPath, gifEncoder, encoderParams);

                    encoderParams.Param[0] = new EncoderParameter(Encoder.SaveFlag, (long)EncoderValue.FrameDimensionTime);
                    for (int i = 1; i < gifFiles.Count; i++)
                    {
                        using (Bitmap frame = new Bitmap(gifFiles[i]))
                        {
                            firstFrame.SaveAdd(frame, encoderParams);
                        }
                    }

                    encoderParams.Param[0] = new EncoderParameter(Encoder.SaveFlag, (long)EncoderValue.Flush);
                    firstFrame.SaveAdd(encoderParams);
                }

                Console.WriteLine($"Animated GIF created at '{animatedPath}'.");
            }
            else
            {
                Console.WriteLine("No GIF frames were generated; animated GIF not created.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
                return codec;
        }
        return null;
    }
}