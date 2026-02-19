class Program
{
    static void Main()
    {
        Console.Write("Шлях до вихiдного файлу: ");
        string sourcePath = Console.ReadLine();

        Console.Write("Шлях до файлу призначення: ");
        string destinationPath = Console.ReadLine();

        try
        {
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(sourceStream))
            using (FileStream destinationStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(destinationStream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine("Копiювання успiшно завершено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Сталася помилка: " + ex.Message);
        }
    }
}
