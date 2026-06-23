using Microsoft.EntityFrameworkCore;
using TodoMvc.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1) 註冊 MVC：讓 Controller 能回傳 View
builder.Services.AddControllersWithViews();

// 2) 註冊 EF Core，使用 SQLite，資料存在專案資料夾的 todo.db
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();