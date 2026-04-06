using Able_Tailor_ERP_System.Data;
using Able_Tailor_ERP_System.Repositories;
using System;
using System.IO;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllersWithViews();

    builder.Services.AddScoped<CustomerRepository>();
    builder.Services.AddScoped<OrderRepository>();
    builder.Services.AddScoped<InventoryRepository>();
    builder.Services.AddScoped<MeasurementRepository>();
    builder.Services.AddScoped<IncomeRepository>();
    builder.Services.AddScoped<UserRepository>();

    var app = builder.Build();

    var dbInitializer = new AppDbInitializer(builder.Configuration);
    try
    {
        dbInitializer.Initialize();
    }
    catch (Exception ex)
    {
        File.WriteAllText("db_error.txt", ex.ToString());
    }

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=Login}/{id?}");

    app.Run();
}
catch (Exception mainEx)
{
    File.WriteAllText("fatal_error.txt", mainEx.ToString());
    throw;
}
