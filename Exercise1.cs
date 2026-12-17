using System;
using System.IO;

public class Exercise1
{
    public static void Run()
    {
        Directory.CreateDirectory("data");

        using (StreamWriter writer = new StreamWriter("data/notes.txt"))
        {
            writer.WriteLine("Zoxirshox");
            writer.WriteLine("File handling");
            writer.WriteLine("StreamReader qanday ishlaydi?");
        }

        using (StreamReader reader = new StreamReader("data/notes.txt"))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}
