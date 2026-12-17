using System;
using System.IO;

public class Exercise3
{
    public static void Run()
    {
        Directory.CreateDirectory("data");

        using (StreamWriter writer = new StreamWriter("data/app.log"))
        {
            writer.WriteLine("INFO | Dastur ishga tushdi");
            writer.WriteLine("ERROR | Fayl topilmadi");
            writer.WriteLine("INFO | Foydalanuvchi qayta urinmoqda");
            writer.WriteLine("WARNING | Ikkinchi urinish");
            writer.WriteLine("ERROR | Faylni o'qib bo'lmadi");
        }

        int errorCount = 0;

        using (StreamReader reader = new StreamReader("data/app.log"))
        using (StreamWriter writer = new StreamWriter("data/errors.txt"))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("ERROR"))
                {
                    writer.WriteLine(line);
                    errorCount++;
                }
            }
        }

        Console.WriteLine("Xatolar soni: " + errorCount);
    }
}
