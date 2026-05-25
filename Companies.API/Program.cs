using Companies.API.Extensions;
using Companies.API.Services;
using Microsoft.AspNetCore.DataProtection;

//Add this too secret json (right click on Companies API => Manage user secrets => paste)
//Important to have secretkey inside same key "JwtSettings" as used in appsettings.json for get both sections!!!!
//{
//     "password": "password",
//     "JwtSettings": {
//        "secretkey": "ThisMustBeRealltLong!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
//        }
//}

namespace Companies.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection-Keys")))
                .SetApplicationName("CompaniesAPI");

            builder.Services.ConfigureSql(builder.Configuration);
            builder.Services.ConfigureControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddRepositories();
            builder.Services.AddServiceLayer();

            builder.Services.ConfigureAuthentication(builder.Configuration);
            builder.Services.ConfigureIdentity();
            builder.Services.ConfigureAuthorization();

            builder.Services.AddHostedService<DataSeedHostingService>();
            builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MapperProfile>());
            builder.Services.ConfigureCors();

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            app.ConfigureExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(options =>
                {
                    options.RouteTemplate = "openapi/{documentName}.json";
                });
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "Companies API v1");
                    options.RoutePrefix = "swagger";
                });
            }

            app.MapGet("/", () => Results.Redirect("/swagger"))
               .ExcludeFromDescription();

            app.UseHttpsRedirection();
            app.UseCors();

            app.UseAuthentication();
            app.UseAuthorization();

            // app.UseDemoMiddleware();
            app.MapControllers();

            app.Run();
        }
    }
}
