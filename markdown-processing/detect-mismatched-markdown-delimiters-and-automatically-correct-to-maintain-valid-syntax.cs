// Detect mismatched Markdown delimiters and automatically correct them to maintain valid syntax.

using System;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with mismatched delimiters
            string markdown = @"# Sample Document

This is a *sample* paragraph with **bold text and *italic text that is not closed.

Here is a code snippet: `Console.WriteLine(""Hello World!"");

Another line with __underline but missing closing.

End of document.";

            Console.WriteLine("Original Markdown:");
            Console.WriteLine(markdown);
            Console.WriteLine("\n---\n");

            string corrected = CorrectMarkdownDelimiters(markdown);

            Console.WriteLine("Corrected Markdown:");
            Console.WriteLine(corrected);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string CorrectMarkdownDelimiters(string input)
    {
        // Delimiters to check: **, __, *, _, `
        var sb = new StringBuilder(input);

        // Helper to ensure even count of a delimiter
        void EnsureEven(string delimiter)
        {
            int count = 0;
            int index = 0;
            while ((index = sb.ToString().IndexOf(delimiter, index, StringComparison.Ordinal)) != -1)
            {
                count++;
                index += delimiter.Length;
            }

            if (count % 2 != 0)
            {
                // Append missing closing delimiter at the end of the document
                sb.Append(delimiter);
            }
        }

        // Process multi-character delimiters first
        EnsureEven("**");
        EnsureEven("__");

        // Then single-character delimiters
        EnsureEven("*");
        EnsureEven("_");
        EnsureEven("`");

        return sb.ToString();
    }
}