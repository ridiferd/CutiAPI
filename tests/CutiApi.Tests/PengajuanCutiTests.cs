using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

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
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Jumlah_hari_di_luar_rentang_mengembalikan_400(int hari)
    {
        var res = await _client.PostAsJsonAsync("/api/cuti",
            new { namaPegawai = "Budi Santoso", tanggalMulai = Besok, jumlahHari = hari });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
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

        Assert.Contains("/api/cuti", json);
        Assert.Contains("\"openapi\"", json);
    }
}