using MansouraConsumerBlazorApp.Models;
using MansouraConsumerBlazorApp.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace MansouraConsumerBlazorApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddHttpClient<IServices<Employee>, EmployeeService>(httpclient => {
                httpclient.BaseAddress = new Uri(builder.Configuration["ProviderUrl"]);
            });
            builder.Services.AddHttpClient<IServices<Department>, DepartmentService>(httpclient => {
                httpclient.BaseAddress = new Uri(builder.Configuration["ProviderUrl"]);
            });
            //builder.Services.AddScoped<IServices<Employee>,EmployeeService>();
            //builder.Services.AddScoped<IServices<Department>,DepartmentService>();

            //builder.Services.AddScoped(sp => 
            //    new HttpClient { 
            //        BaseAddress = new Uri(builder.Configuration["ProviderUrl"]) 
            //    });

            await builder.Build().RunAsync();
        }
    }
}
