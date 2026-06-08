//public static class program
//{
//    public static async Task Main(string[] args)
//    {
//        string path = "text.txt";
//        string text = "Hello world!";
//        using (StreamWriter sw = new StreamWriter(path))
//        {
//            await sw.WriteAsync(text);
//        }

//        using (StreamWriter sr = new StreamWriter(path))
//        {
//            string resultText = sr.ReadLineAsync() ?? string.Empty;
//            Console.WriteLine(resultText);
//        }

//        using Example ex = new Example();
//        Console.WriteLine("this is using block");

//    }
//}


//class Example : IDisposable
//    {
//        public void Dispose()
//        {
//            Console.WriteLine("Example dispose method");
//        }
//    }


#region
//string projectPath = Directory.GetParent(Environment.CurrentDirectory)?
//    .Parent?
//    .Parent?
//    .FullName ?? string.Empty;
//string dataFolderName = "Data";
//string dataFolder = Path.Combine(projectPath, dataFolderName);
//string fileName = "Numbers.txt";
//string filePath = Path.Combine(dataFolder, fileName);
//int numbersCount = 100;
//int min = 1;
//int max = 100;
//if (!Directory.Exists(Path.Combine(dataFolder)))
//{
//    Directory.CreateDirectory(dataFolder);
//}
//using(StreamWriter sw = new StreamWriter(filePath))
//{
//    for(int i = 0; i < numbersCount; i++)
//    {
//        sw.WriteLine(Random.Shared.Next(min, max + 1));
//    }
//}
#endregion

