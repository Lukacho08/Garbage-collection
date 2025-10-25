using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garbage_collection
{
    internal class LoggerExample
    {
        public class TemporaryLogger : IDisposable
        {
            public TemporaryLogger()
            {
                Console.WriteLine("Logger opened");
            }
            public void Dispose()
            {
                Console.WriteLine("Logger closed");
            }
        }

    }
}