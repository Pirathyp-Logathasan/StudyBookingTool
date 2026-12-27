using System.IO;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using StudyBookingTool.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<StudyDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration["ConnectionStrings:DbContextConnection"]
    );
});

builder.Services.AddDefaultIdentity<IdentityUser>(options =>{
    options.SignIn.RequireConfirmedAccount = false; // (disable email confirmation requirement for easy local testing)
})
.AddRoles<IdentityRole>() // enagles roles
.AddEntityFrameworkStores<StudyDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddSession(options => {
    
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IRoomRepository,RoomRepository>();
builder.Services.AddScoped<IReservationRepository,ReservationRepository>();
builder.Services.AddScoped<IAttributeRepository,AttributeRepository>();


builder.Services.AddSerilog((loggerConfiguration) =>
{
    //Add Logger with Serilog and timestamps for each log file.
    loggerConfiguration
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File($"Logs/app_{DateTime.Now:yyyMMdd_HHmmss}.log")
    //Exludes Executed DbCommand and information logging level so the log file doesn't get overfiled. Can be removed if log content is valued.
            .Filter.ByExcluding(e => e.Properties.TryGetValue("SourceContext", out var value) &&
                    e.Level == LogEventLevel.Information &&
                    e.MessageTemplate.Text.Contains("Executed DbCommand"));
});

var app = builder.Build();
try{
    // Ensure database creation
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<StudyDbContext>();
        db.Database.EnsureCreated();
    }
}
catch (Exception e)
{
    app.Logger.LogCritical(e,"EnsureCreated failed");
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();
app.UseSession(); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

