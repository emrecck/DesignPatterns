using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodDesignPattern
{
    internal class PdfExporter : IExporter
    {
        public Task Export()
        {
            Console.WriteLine("PdfExporter -> Export Method -> runned");
            Console.WriteLine("Exporting data to PDF format...");
            // Simulate PDF export logic here
            return Task.CompletedTask;
        }
    }
}
