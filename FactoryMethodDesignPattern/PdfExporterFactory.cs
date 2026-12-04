namespace FactoryMethodDesignPattern
{
    internal class PdfExporterFactory : ExporterFactory
    {
        public override IExporter CreateInstence()
        {
            return new PdfExporter();
        }
    }
}
