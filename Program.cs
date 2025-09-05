namespace ASP.NET_Core_MVC_A02;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        //builder.Services.AddControllers(); // API
        builder.Services.AddControllersWithViews(); // MVC
        var app = builder.Build();
        app.UseStaticFiles();

        //app.MapGet("/", () => "Hello World!");

        //app.MapControllerRoute(name: "Default", pattern: "{Controller}/{Action}/{id:int?}");

        app.MapControllerRoute(name: "Default", pattern: "{Controller=home}/{Action=index}/{id?}");

        app.Run();
    }
}


