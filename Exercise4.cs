using System;
using System.IO;
using System.Text;

public class Exercise4
{
    public static void Run()
    {
        using (MemoryStream memory = new MemoryStream())
        {
            using (StreamWriter writer = new StreamWriter(
                memory, Encoding.UTF8, 1024, true))
            {
                writer.WriteLine("Birinchi qator");
                writer.WriteLine("Ikkinchi qator");
                writer.WriteLine("Uchinchi qator");
            }

            Console.WriteLine(memory.Length);

            memory.Position = 0;

            using (StreamReader reader = new StreamReader(
                memory, Encoding.UTF8, true, 1024, true))
            {
                string text = reader.ReadToEnd();

                Console.WriteLine(text);
            }
        }
    }
}
