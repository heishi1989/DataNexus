using DataNexus.Application;
using DataNexus.Shared;
using DataNexus.Infrastructure;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DataNexus.EdgeHost;
using DataNexus.Infrastructure.Plugins;
using DataNexus.Domain.Interfaces;
using DataNexus.Application.Pipeline;

//Console.WriteLine("===DataNexus edgeHost Demo ngay 1===");
//Console.WriteLine("Test doc CSV");
//var csvPath = Path.Combine(AppContext.BaseDirectory, "data", "demo.csv");


//var csvSource = new CsvDataSource(csvPath);

//// Dang ky event log de quan sat
//csvSource.OnLog += msg => Console.WriteLine(msg);

// Doc du lieu
//foreach (var line in csvSource.ReadData())
//{
//    Console.WriteLine(line);
//}

//Console.WriteLine("Tinh so ngau nhien");
//var randomSource = new RandomNumberDataSource(5);
//foreach (var num in randomSource.ReadData())
//{
//    Console.WriteLine($"Random: {num}");
//}

//Console.WriteLine("===DataNexus edgeHost Demo ngay 2===");
//var csvPath2 = Path.Combine(AppContext.BaseDirectory, "data", "demo.csv");

//Console.WriteLine("=== DataNexus EdgeHost Demo - Ngày 3 ===");

//// Khoi tao cac thanh phan
//IDataSource<string> source = new CsvDataSource(csvPath2);
//IDataProcessor<string, string> processor = new UpperCaseProcessor();
//IDataSink<string> sink = new ConsoleDataSink<string>();

//// Tao pipeline
//var pipeline = new Pipeline<string, string>(source, processor, sink);

//// Dang ky su kien log
//pipeline.OnLog += msg => Console.WriteLine(msg);

//var builder = Host.CreateApplicationBuilder(args);

//// 1) Configuration (appsettings.json + env)
//builder.Configuration
//    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
//    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
//    .AddEnvironmentVariables();

//// 2) Logging
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();

//// 3) Options binding
//builder.Services.Configure<PipelineOptions>(builder.Configuration.GetSection("Pipeline"));
//builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));

//// 4) Đăng ký Application & Infrastructure
//builder.Services
//    .AddApplication()
//    .AddDataPipeline<string, string, CsvDataSource, UpperCaseProcessor, ConsoleDataSink<string>>();

//builder.Services.AddSingleton<IDataSource<string>>(sp => new CsvDataSource(csvPath2));

//builder.Services.AddInfrastructure(builder.Configuration);

//// 5) HostedService (nơi chạy pipeline)
//builder.Services.AddHostedService<EdgeWorker>();

//// 6) (Optional) chạy như Windows Service khi publish
//builder.Services.AddWindowsService(o => o.ServiceName = "DataNexus Edge");

//await builder.Build().RunAsync();

Console.WriteLine("=== DataNexus EdgeHost Demo – Ngày 5–6 ===");

var services = new ServiceCollection();

// Cau hinh cac plugin
var csvPath = Path.Combine(AppContext.BaseDirectory, "Data", "demo.csv");
var outputPath = Path.Combine(AppContext.BaseDirectory, "Data", "Output.txt");

// Dang ky DI
services.AddSingleton<IDataSource<String>>(new CsvDataSource(csvPath));

// Co the thay doi processor tai day
// services.AddSingleton<IDataProcessor<string,string>, UpperCaseProcessor>();
services.AddSingleton<IDataProcessor<string, string>, ReverseProcessor>();

// Sink chon console hoac file
services.AddSingleton<IDataSink<string>>(new FileDataSink(outputPath));
//services.AddSingleton<IDataSink<string>, ConsoleDataSink<string>>();

services.AddSingleton<Pipeline<string, string>>();

var provider = services.BuildServiceProvider();
var pipeline = provider.GetRequiredService<Pipeline<string, string>>();

// Dang ky su kien log
pipeline.OnLog += msg => Console.WriteLine($"[LOG] {msg}");

// thuc thi pipeline
pipeline.Execute();

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddPersistence(builder.Configuration);
var app = builder.Build();
await app.RunAsync();


