using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Application.Pipeline
{
    /// <summary>
    /// đường ống du lieu cua NexusData: Luon xu ly du lieu tong quat: Source -> Processor -> Sink
    /// </summary>
    /// <typeparam name="TIn"></typeparam>
    /// <typeparam name="TOut"></typeparam>
    public class Pipeline<TIn, TOut> : IPipeline<TIn, TOut>
    {
        private readonly IDataSource<TIn> _source;
        private readonly IDataProcessor<TIn, TOut> _processor;
        private readonly IDataSink<TOut> _sink;

        // 🎯 Event - cho phép pipeline phát log ra ngoài
        public event Action<string>? OnLog;

        public Pipeline(IDataSource<TIn> source, IDataProcessor<TIn, TOut> processor, IDataSink<TOut> sink)
        {
            _source = source;
            _processor = processor;
            _sink = sink;
        }

        public void Execute()
        {
            OnLog?.Invoke("=== Pipeline bắt đầu thực thi ===");
            var inputData = _source.ReadData();
            foreach (var item in inputData)
            {
                var result = _processor.Process(item);
                _sink.WritenData(new[] { result });

                // Phát log sau mỗi bước
                OnLog?.Invoke($"Processed item: {item} -> {result}");
            }

            OnLog?.Invoke("=== Pipeline hoàn tất ===");
        }

        public Task ExecuteAsync(CancellationToken ct = default)
            => Task.Run(() => Execute(), ct);
    }
}
