using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MVC02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region configure services
            builder.Services.AddControllersWithViews();
            #endregion

            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
               app.UseDeveloperExceptionPage();
            }
            app.UseRouting();
            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapGet("/", async context =>
            //    {
            //        await context.Response.WriteAsync("Hello World!");
            //    });
           // });
           //app.MapGet("/", () => "Hello World!");
           // app.MapGet("/{name}",async context =>
           // {
           //    // var name = context.GetRouteValue("name");
           //     await context.Response.WriteAsync($"Hello:{context.Request.RouteValues["name"]}");
               
           // }
           // );
           app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id:int?}",
                defaults: new { controller = "Home", action = "Index" }

                );
            app.Run();

        }

    }
}