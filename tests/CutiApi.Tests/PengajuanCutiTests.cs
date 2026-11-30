using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CutiApi.Models;
using CutiApi.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CutiApi.Tests;

public class PengajuanCutiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static string Besok => DateOnly.FromDateTime(DateTime.Today.AddDays(1)).ToString("yyyy-MM-dd");

    [Fact]
    public async Task Pengajuan_valid_mengembalikan_201()
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Budi Santoso", tanggalMulai = Besok, jumlahHari = 3 });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        Assert.NotNull(res.Headers.Location);
        var tersimpan = await res.Content.ReadFromJsonAsync<PengajuanCuti>();
        Assert.NotNull(tersimpan);
        Assert.True(tersimpan.Id > 0);
        Assert.Equal("Budi Santoso", tersimpan.NamaPegawai);
        var dilihat = await _client.GetFromJsonAsync<PengajuanCuti>(res.Headers.Location);
        Assert.Equal(tersimpan, dilihat);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    public async Task Batas_jumlah_hari_dan_tanggal_hari_ini_diterima(int hari)
    {
        var hariIni = DateOnly.FromDateTime(DateTime.Today);
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Budi Santoso", tanggalMulai = hariIni, jumlahHari = hari });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Jumlah_hari_di_luar_rentang_mengembalikan_400(int hari)
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Budi Santoso", tanggalMulai = Besok, jumlahHari = hari });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        using var problem = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        Assert.Equal(400, problem.RootElement.GetProperty("status").GetInt32());
        Assert.True(problem.RootElement.GetProperty("errors").TryGetProperty("JumlahHari", out _));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Nama_tidak_valid_mengembalikan_400(string? nama)
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = nama, tanggalMulai = Besok, jumlahHari = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        using var problem = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        Assert.True(problem.RootElement.GetProperty("errors").TryGetProperty("NamaPegawai", out _));
    }

    [Fact]
    public async Task Tanggal_di_masa_lalu_mengembalikan_400()
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Budi Santoso", tanggalMulai = "2020-01-01", jumlahHari = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Sisa_cuti_tidak_cukup_mengembalikan_400()
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Siti Rahma", tanggalMulai = Besok, jumlahHari = 5 });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Contains("Sisa cuti", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Endpoint_tercantum_di_dokumen_OpenAPI()
    {
        var json = await _client.GetStringAsync("/openapi/v1.json");

        using var dokumen = JsonDocument.Parse(json);
        var post = dokumen.RootElement.GetProperty("paths").GetProperty("/api/cuti").GetProperty("post");
        Assert.Equal("AjukanCuti", post.GetProperty("operationId").GetString());
        Assert.True(post.GetProperty("responses").TryGetProperty("201", out _));
    }

    [Fact]
    public async Task Sisa_cuti_diperiksa_secara_async_sebelum_pengajuan_disimpan()
    {
        var repository = new SisaCutiTertunda();
        using var factoryDenganRepository = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISisaCutiRepository>();
                services.AddSingleton<ISisaCutiRepository>(repository);
            }));
        using var client = factoryDenganRepository.CreateClient();
        var pengajuan = client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Pegawai Uji", tanggalMulai = Besok, jumlahHari = 2 });

        try
        {
            var nama = await repository.Dipanggil.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal("Pegawai Uji", nama);
            Assert.False(pengajuan.IsCompleted);
        }
        finally
        {
            repository.Hasil.TrySetResult(1);
        }

        var res = await pengajuan;
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Contains("Sisa cuti", await res.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/cuti/1")).StatusCode);
    }

    private sealed class SisaCutiTertunda : ISisaCutiRepository
    {
        public TaskCompletionSource<string> Dipanggil { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<int> Hasil { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task<int> GetSisaHariAsync(string namaPegawai, CancellationToken ct = default)
        {
            Dipanggil.TrySetResult(namaPegawai);
            return await Hasil.Task.WaitAsync(ct);
        }
    }
}