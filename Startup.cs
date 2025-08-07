using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BatchHangfireAPI.Services;
using BatchHangfireAPI.Models;

namespace BatchHangfireAPI
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration) => Configuration = configuration;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddHangfire(config => config.UseMemoryStorage());
            services.AddHangfireServer();

            services.AddSingleton<OrdersPayloadToDatabaseMapperService>();
            services.AddSingleton<StagingQueueService<OrdersRoot>>();
            services.AddSingleton<BatchProcessorService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IRecurringJobManager recurringJobs, BatchProcessorService processor)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();

            app.UseHangfireDashboard();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHangfireDashboard();
            });

            recurringJobs.AddOrUpdate("ProcessEvery30Min", () => processor.FlushAndInsertAsync(), "*/30 * * * *");
        }
    }
}