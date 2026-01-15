using KindomHospital.Infrastructure.Data.Seed;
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

builder.Services.AddScoped<KindomHospital.Domain.Interfaces.IDoctorRepository, KindomHospital.Infrastructure.Repositories.DoctorRepository>();
builder.Services.AddScoped<KindomHospital.Domain.Interfaces.IMedicamentRepository, KindomHospital.Infrastructure.Repositories.MedicamentRepository>();
builder.Services.AddScoped<KindomHospital.Domain.Interfaces.IPatientRepository, KindomHospital.Infrastructure.Repositories.PatientRepository>();
builder.Services.AddScoped<KindomHospital.Domain.Interfaces.ISpecialtyRepository, KindomHospital.Infrastructure.Repositories.SpecialtyRepository>();
builder.Services.AddScoped<KindomHospital.Domain.Interfaces.IConsultationsRepository, KindomHospital.Infrastructure.Repositories.ConsultationsRepository>();
builder.Services.AddScoped<KindomHospital.Domain.Interfaces.IOrdonanceRepository, KindomHospital.Infrastructure.Repositories.OrdonanceRepository>();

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
