using System;
using System.IO;
using System.Text;

public class Exercise2
{
    public static void Run()
    {
        Directory.CreateDirectory("data");

        string text = "Birinchi fayl yaratildi.";
        byte[] bytes = Encoding.UTF8.GetBytes(text);

        using (FileStream file = new FileStream(
            "data/source.bin", FileMode.Create, FileAccess.Write))
        {
            file.Write(bytes, 0, bytes.Length);
        }

        byte[] buffer = new byte[4];

        using (FileStream source = new FileStream(
            "data/source.bin", FileMode.Open, FileAccess.Read))
        using (FileStream destination = new FileStream(
            "data/copy.bin", FileMode.Create, FileAccess.Write))
        {
            int bytesRead;

            while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                destination.Write(buffer, 0, bytesRead);
            }
        }

        string result = File.ReadAllText("data/copy.bin");

        Console.WriteLine(result);

        Console.WriteLine(new FileInfo("data/source.bin").Length);
        Console.WriteLine(new FileInfo("data/copy.bin").Length);
    }
}
