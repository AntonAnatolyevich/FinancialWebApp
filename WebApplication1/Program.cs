using Microsoft.EntityFrameworkCore;
using FinancialApp.Data;
using FinancialApp.Services;
using FinancialApp.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlite("Data Source=financialapp.db"));

builder.Services.AddScoped(typeof(IBaseModelRepo<>), typeof(BaseModelRepo<>));

builder.Services.AddScoped(typeof(IFinancialService), typeof(FinancialService));


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();
app.Run();

