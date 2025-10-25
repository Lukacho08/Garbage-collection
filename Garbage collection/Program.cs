using static Garbage_collection.LoggerExample;

using (var logger = new TemporaryLogger())
{
    Console.WriteLine("Logging some data...");
}

Console.WriteLine("Program finished.");