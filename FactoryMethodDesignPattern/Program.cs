using FactoryMethodDesignPattern;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

var exporterFactory = new PdfExporterFactory();
var exporter = exporterFactory.CreateInstence();
await exporter.Export();

host.Run();
