using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanSlides v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleanslides/cleanslides-sdk-1.0.0.zip
class Program
{
    [DllImport("cleanslides_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cleanslides_render_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "board_deck.json");
        Console.WriteLine("CleanSlides v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleanslides/manual.html");
    }
}
