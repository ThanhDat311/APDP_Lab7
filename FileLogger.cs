using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class FileLogger: ILogger
    {
        public void Log(string message) 
        {
            Console.WriteLine($"[File log]: {message}");
        }
    }
}
