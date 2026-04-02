using ERI.Providers;

namespace ERI
{
    public static class AspNetCoreWebApp
    {
        public static void AspNetCoreWebAppRun(string[] args)
        {

            DynamicConfig.DynamicConfigurationGo(args);

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Add services to the container.
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

            EnovaLoader.Instance.EnovaUser = DynamicConfig.User;
            EnovaLoader.Instance.EnovaPassword = DynamicConfig.Pass;
            EnovaLoader.Instance.Port = DynamicConfig.Port;
            EnovaLoader.Instance.EnovaFirma = DynamicConfig.Firma;
            EnovaLoader.Instance.EnovaPath = DynamicConfig.Path;

            Config.InitEnova();

            var app = builder.Build();

            app.Urls.Add("http://*:25263");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
        
    }
}
