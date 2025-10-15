using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class Logger: ILogger
    {
       private readonly string _logFilePath;

        public Logger(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public void Log(string message)
        {
            // For simplicity, we'll just write to the console.
            // In a real application, you would write to a file or other logging infrastructure.
            Console.WriteLine($"Log Entry: {message}");
        }
    }
}
