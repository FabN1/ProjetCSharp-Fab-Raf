using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, lc) =>
    lc.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<KindomHospital.Application.Services.DoctorService>();
builder.Services.AddScoped<KindomHospital.Application.Services.MedicamentService>();
builder.Services.AddScoped<KindomHospital.Application.Services.PatientService>();
builder.Services.AddScoped<KindomHospital.Application.Services.SpecialtyService>();
builder.Services.AddScoped<KindomHospital.Application.Services.ConsultationService>();
builder.Services.AddScoped<KindomHospital.Application.Services.OrdonanceService>();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API swagger");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
    await DbSeeder.Seed(db);
}


app.Run();
