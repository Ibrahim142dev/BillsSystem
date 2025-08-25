using BillsSystem.BLL.Mapper;
using BillsSystem.BLL.Reposatory.ClientR;
using BillsSystem.BLL.Reposatory.CompanyTypeR;
using BillsSystem.BLL.Reposatory.CopmanyR;
using BillsSystem.BLL.Reposatory.ItemR;
using BillsSystem.BLL.Reposatory.SalesInvoiceRepo;
using BillsSystem.BLL.Reposatory.Typeee;
using BillsSystem.BLL.Reposatory.UnitR;
using BillsSystem.BLL.Reposatory.UnitRepo;
using BillsSystem.DAL.DataBase;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICompanyRepo, CompanyRepo>();
builder.Services.AddScoped<ITypeeRepo, TypeeRepo>();
builder.Services.AddScoped<IUnitRepo, UnitRepo>();
builder.Services.AddScoped<ISalesInvoiceRepo, SalesInvoiceRepo>();
builder.Services.AddScoped<IClientRepo, ClientRepo>();
builder.Services.AddScoped<IItemRepo, ItemRepo>();

// Add DataBase
builder.Services.AddDbContext<DbContainer>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("BillsSystem")));

// Mapper
builder.Services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
