namespace ECommerce_Asseessment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            
            app.MapControllerRoute(//genral route
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id:int?}")
                .WithStaticAssets();
            //controler/action
            //app.MapControllerRoute(
            //    name: "Member",
            //    pattern: "Playr/{action}",
            //    defaults: new
            //    {
            //        Controllers ="Member",
            //        action="Index"
            //    }
            //    );

                
            app.Run();
        }
    }
}
