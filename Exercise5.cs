using System;
using System.IO;
using System.Text;

public class Exercise5
{
    public static void Run()
    {
        int totalLines = 0;
        int errorLines = 0;

        using (StreamReader reader = new StreamReader("data/app.log"))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                totalLines++;

                if (line.Contains("ERROR"))
                {
                    errorLines++;
                }
            }
        }

        using (MemoryStream memory = new MemoryStream())
        {
            using (StreamWriter writer = new StreamWriter(
                memory, Encoding.UTF8, 1024, true))
            {
                writer.WriteLine("Jami qator: " + totalLines);
                writer.WriteLine("ERROR qatorlari: " + errorLines);
            }

            memory.Position = 0;

            using (StreamReader reader = new StreamReader(
                memory, Encoding.UTF8, true, 1024, true))
            using (StreamWriter writer = new StreamWriter("data/report.txt"))
            {
                string report = reader.ReadToEnd();

                writer.Write(report);
            }
        }
    }
}
