namespace FactoryMethodDesignPattern
{
    internal class ExcelExporterFactory : ExporterFactory
    {
        public override IExporter CreateInstence()
        {
            return new ExcelExporter();
        }
    }
}
