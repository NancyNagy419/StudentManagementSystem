using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Filters;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LogActionFilter>();
});
builder.Services.AddScoped<LogActionFilter>();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    var url = context.Request.Path;
    Console.WriteLine($"Request URL: {url}");
    await next.Invoke();
});

app.UseMiddleware<StudentManagementSystem.Middleware.RequestLoggingMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
             name: "route1",
             pattern: "/AllStudents.com",
             defaults: new { controller = "Student", action = "index" })
    .WithStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
