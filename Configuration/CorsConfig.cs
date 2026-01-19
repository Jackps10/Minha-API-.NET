using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApiFuncional.Configuration
{
    public static class CorsConfig
    {
        public static WebApplicationBuilder AddCorsConfig(this WebApplicationBuilder builder)
        {
            //configurando o cors para permitir requisições de qualquer origem
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Development", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
                options.AddPolicy("Production", builder =>
                {
                    builder.WithOrigins("https://localhost:9000") // substitua pela sua origem de produção
                           .WithMethods("POST")
                           .AllowAnyHeader();
                });
            });

            return builder;
        }
    }
}
