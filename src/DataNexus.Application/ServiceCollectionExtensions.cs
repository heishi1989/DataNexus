using DataNexus.Application.Pipeline;
using DataNexus.Domain.Interfaces;
using DataNexus.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace DataNexus.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký open-generic: IPipeline<,> -> Pipeline<,>
    /// (chỉ map interface tới class; chưa có Source/Processor/Sink thì DI vẫn thiếu)
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient(typeof(IPipeline<,>), typeof(Pipeline<,>));
        return services;
    }


    /// <summary>
    /// Helper để đăng ký trọn bộ 1 pipeline cụ thể:
    /// Source, Processor, Sink và binding IPipeline<TIn,TOut>.
    /// Gọi cái này khi bạn đã có 3 lớp cụ thể (không bắt buộc tạo ngay).
    /// </summary>
    public static IServiceCollection AddDataPipeline<TIn, TOut, TSource, TProcessor, TSink>(this IServiceCollection services)
        where TSource : class, IDataSource<TIn>
        where TProcessor : class, IDataProcessor<TIn, TOut>
        where TSink : class, IDataSink<TOut>
    {
        //services.AddSingleton<IDataSource<TIn>, TSource>();
        services.AddSingleton<IDataProcessor<TIn, TOut>, TProcessor>();
        services.AddSingleton<IDataSink<TOut>, TSink>();

        // Nếu muốn ràng buộc IPipeline<TIn,TOut> riêng (bên cạnh open-generic ở trên):
        services.AddTransient<IPipeline<TIn, TOut>, Pipeline<TIn, TOut>>();
        return services;
    }
}
