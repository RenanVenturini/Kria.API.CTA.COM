using Kria.Api.Cta.Com.LIB.BLL;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.Text;

namespace Kria.Api.Cta.Com
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors();
            services.AddControllers();

            var enableDbTest = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development"
                || Configuration.GetValue<bool>("Features:EnableDbTest");
            services.AddSingleton(new FeatureFlags
            {
                EnableDbTest = enableDbTest,
                HealthKey = Configuration["Features:HealthKey"]
            });


            //Ativar Autenticação
            var key = Encoding.ASCII.GetBytes(TokenBLL.Secret);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,

                };
            });
            //Fim da Ativação

            //Descrição do Swagger
            services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });


                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "Versão 1.25.49.1",
                    Title = "KRIA.API.CTA.COM",
                    Description = "API para gerar processos",
                    Contact = new OpenApiContact
                    {
                        Name = "Kria Tecnologia",
                        Email = "contato@kria.com.br",
                        Url = new Uri("http://www.kria.com.br"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Kria Tecnologia",
                        Url = new Uri("http://www.kria.com.br"),
                    }

                });
            });

            services.AddLib();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

            }

            app.UseHttpsRedirection();

            //Habilitar o Swagger
            app.UseStaticFiles();

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Products V1");
            });
            //Fim Habilitar o Swagger

            app.UseCors(option => option
                                    .AllowAnyOrigin()
                                    .AllowAnyHeader()
                                    .AllowAnyMethod());

            //Validação de Localização e Cultura
            var supportedCultures = new[]
            {
                new CultureInfo("pt-BR"),
                new CultureInfo("en-US"),
                new CultureInfo("es-ES")
            };
            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("pt-BR"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            };

            localizationOptions.RequestCultureProviders.Insert(0, new AcceptLanguageHeaderRequestCultureProvider());

            app.UseRequestLocalization(localizationOptions);


            app.UseRouting();

            app.UseMiddleware(typeof(ErrorHandlingMiddleware));

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
