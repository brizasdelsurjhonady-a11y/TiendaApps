using TiendaApps.Database;
using TiendaApps.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<Conexion>();
builder.Services.AddScoped<CategoriaDAL>();
builder.Services.AddScoped<ProductoDAL>();
builder.Services.AddScoped<VentaDAL>();
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TiendaApps API v1");
    c.RoutePrefix = "swagger";
});

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.Run();