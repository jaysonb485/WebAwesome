using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WebAwesomeBlazor.Extended;

namespace WebAwesomeBlazor
{
    public static class Config
    {
        public static IServiceCollection AddWebAwesome(this IServiceCollection services, Action<WebAwesomeOptions>? options = null)
        {
            services.AddScoped<IConfirmDialog, ConfirmDialogService>();
            services.AddScoped<ToastService>();
            services.TryAddScoped<HtmlRenderer>();

            var optionsBuilder = services.AddOptions<WebAwesomeOptions>()
                                 .BindConfiguration("WebAwesome");

            if (options != null)
            {
                optionsBuilder.Configure(options);
            }



            return services;
        }


    }

    internal class WAOptionsService
    {
        WebAwesomeOptions? Options { get; set; }
    }

    public class WebAwesomeOptions
    {
        public string WebAwesomeVersion = "3.15.0";
        public string? WebAwesomeKitCode;
        public string? FontAwesomeProKitCode;

        public string? FontAwesomeFamily;
        public string? FontAwesomeVariant;
    }

}
