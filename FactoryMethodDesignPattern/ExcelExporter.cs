using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodDesignPattern
{
    internal class ExcelExporter : IExporter
    {
        public Task Export()
        {
            Console.WriteLine("ExcelExporter -> Export Method -> runned");
            Console.WriteLine("Exporting data to Excel format...");
            // Simulate Excel export logic here
            return Task.CompletedTask;
        }
    }
}
