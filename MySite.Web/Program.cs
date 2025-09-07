using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MySite.Core.Models.Database;
using MySite.Core.Services;
using MySite.Core;
using MySite.Web.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

// Регистрация сервиса пользователей
builder.Services.AddScoped<IUserManager, UsersService>();

builder.Services.AddTransient<ICustomPasswordValidator<Users>,
    CustomPasswordValidator>(serv => new CustomPasswordValidator(
        requiredLength: 5, // минимальная длина
        requireNonAlphanumeric: false, // требуются ли не алфавитно-цифровые символы
        requireLowercase: false, // требуются ли символы в нижнем регистре
        requireUppercase: false, // требуются ли символы в верхнем регистре
        requireDigit: false // требуются ли цифры
    ));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = new Microsoft.AspNetCore.Http.PathString("/Account/Login");
                    options.Cookie.Name = "MySite.Cookie";

                    options.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = async context =>
                        {
                            // Получаем роль пользователя
                            var userManager = context.HttpContext.RequestServices.GetRequiredService<IUserManager>();
                            var userName = context.Principal.Identity.Name;
                            var userRoles = await userManager.GetRolesAsync(userName);

                            // Устанавливаем имя куки в зависимости от роли пользователя
                            if (userRoles.Contains("admin"))
                                context.Options.Cookie.Name = "MySite.AdminCookie";
                            else
                                context.Options.Cookie.Name = "MySite.Cookie";
                        }
                    };
                });

builder.Services.AddTransient<ICustomUserValidator<Users>, CustomUserValidator>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllersWithViews();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ToDo API",
        Description = "An ASP.NET Core Web API for managing ToDo items",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "Example Contact",
            Url = new Uri("https://example.com/contact")
        },
        License = new OpenApiLicense
        {
            Name = "Example License",
            Url = new Uri("https://example.com/license")
        }
    });
});

var app = builder.Build();
var env = app.Services.GetRequiredService<IWebHostEnvironment>();

if (env.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
/*
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
    options.InjectStylesheet("/swagger-ui/custom.css");
});
*/
app.UseSwagger(options =>
{
    options.SerializeAsV2 = true;
});

DefaultFilesOptions options = new DefaultFilesOptions();
        options.DefaultFileNames.Clear(); // удаляем имена файлов по умолчанию
        options.DefaultFileNames.Add("Login.html"); // добавляем новое имя файла
        app.UseDefaultFiles(options);

app.UseStaticFiles();
app.UseDirectoryBrowser();

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationContext>();
    var userManager = services.GetRequiredService<IUserManager>();

    var roleInitializer = new RoleInitializer(context, userManager);
    roleInitializer.InitializeAsync().Wait();
}

app.Run();