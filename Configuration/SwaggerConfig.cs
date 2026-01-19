using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace ApiFuncional.Configuration
{
    public static class SwaggerConfig
    {
        public static WebApplicationBuilder AddSwaggerConfig(this WebApplicationBuilder builder)
        {
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();

            //configurando o swagger para usar autenticação via jwt
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Insira o token JWT desta maneira: Bearer {seu token}"
                });
                // Adiciona o requisito de segurança para usar o esquema definido acima
                c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                        {
                            new OpenApiSecuritySchemeReference("Bearer", document),
                            new List<string>() // 👈 aqui está a correção
                        }
                });
            });

            return builder;
        }
    }
}
