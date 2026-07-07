namespace daylabmcv__
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddCors((options) =>
                {
                    options.AddPolicy("policy1", policy => {
                        policy.WithHeaders("*").WithMethods("*").WithOrigins("*");
                    });

                    options.AddPolicy("policy2", policy => {
                        policy.WithHeaders("").WithMethods("*").WithOrigins("iacsd.com");
                    });

                    options.AddPolicy("policy2", policy => {
                        policy.WithHeaders("content-type").WithMethods("GET").WithOrigins("iacsd.com","google.com");
                    });
                }
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStaticFiles();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseCors();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
