using CutiApi.Models;
using CutiApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();          // OpenAPI 3.2 secara default di .NET 11
builder.Services.AddValidation();       // Atribut validasi dijalankan sebelum handler
builder.Services.AddSingleton<ISisaCutiRepository, InMemorySisaCutiRepository>();
builder.Services.AddSingleton<IPengajuanCutiRepository, InMemoryPengajuanCutiRepository>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapOpenApi();

var cuti = app.MapGroup("/api/cuti").WithTags("Cuti");

cuti.MapPost("/", (PengajuanCuti p, IPengajuanCutiRepository repo) =>
{
    var tersimpan = repo.Tambah(p);
    return TypedResults.Created($"/api/cuti/{tersimpan.Id}", tersimpan);
})
.WithName("AjukanCuti")
.WithSummary("Ajukan cuti pegawai");

cuti.MapGet("/{id:int}", (int id, IPengajuanCutiRepository repo) =>
    repo.Cari(id) is { } p ? Results.Ok(p) : Results.NotFound())
.WithName("LihatCuti");

cuti.MapGet("/sisa/{namaPegawai}", async (string namaPegawai, ISisaCutiRepository store, CancellationToken ct) =>
    TypedResults.Ok(new { namaPegawai, sisaHari = await store.GetSisaHariAsync(namaPegawai, ct) }))
.WithName("LihatSisaCuti");

app.Run();

public partial class Program;