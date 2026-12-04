using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodDesignPattern
{
    internal abstract class ExporterFactory
    {
        public abstract IExporter CreateInstence();

        public Task Export()
        {
            Console.WriteLine("ExporterFactory -> Export Method -> runned");
            var _exporter = CreateInstence();
            return _exporter.Export();
        }
    }
}
