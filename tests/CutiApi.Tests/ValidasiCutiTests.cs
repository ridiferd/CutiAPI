using System.ComponentModel.DataAnnotations;
using CutiApi.Models;
using CutiApi.Services;
using CutiApi.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace CutiApi.Tests;

public class ValidasiCutiTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(12, true)]
    [InlineData(13, false)]
    public void Jumlah_hari_harus_dalam_rentang(int jumlahHari, bool valid)
    {
        var pengajuan = new PengajuanCuti(0, "Budi Santoso", new DateOnly(2026, 12, 1), jumlahHari);
        var context = new ValidationContext(pengajuan) { MemberName = nameof(PengajuanCuti.JumlahHari) };
        var hasil = new List<ValidationResult>();

        Validator.TryValidateProperty(jumlahHari, context, hasil);

        Assert.Equal(valid, hasil.Count == 0);
    }

    [Theory]
    [InlineData(2026, 11, 30, false)]
    [InlineData(2026, 12, 1, true)]
    [InlineData(2026, 12, 2, true)]
    public void Tanggal_mulai_tidak_boleh_di_masa_lalu(int tahun, int bulan, int hari, bool valid)
    {
        using var services = new ServiceCollection()
            .AddSingleton<TimeProvider>(new WaktuTetap())
            .BuildServiceProvider();
        var context = new ValidationContext(new object(), services, null)
        {
            MemberName = nameof(PengajuanCuti.TanggalMulai)
        };

        var hasil = new TidakDiMasaLaluAttribute().GetValidationResult(new DateOnly(tahun, bulan, hari), context);

        Assert.Equal(valid, hasil == ValidationResult.Success);
    }

    [Theory]
    [InlineData(3, true)]
    [InlineData(4, false)]
    public async Task Sisa_cuti_diperiksa_secara_async(int jumlahHari, bool valid)
    {
        var repository = new SisaCutiTertunda();
        using var services = new ServiceCollection()
            .AddSingleton<ISisaCutiRepository>(repository)
            .BuildServiceProvider();
        var pengajuan = new PengajuanCuti(0, "Siti Rahma", new DateOnly(2026, 12, 1), jumlahHari);
        var context = new ValidationContext(pengajuan, services, null)
        {
            MemberName = nameof(PengajuanCuti.JumlahHari)
        };

        var validasi = new SisaCutiCukupAttribute().GetValidationResultAsync(jumlahHari, context);
        Assert.Equal("Siti Rahma", await repository.Dipanggil.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        Assert.False(validasi.IsCompleted);
        repository.Hasil.SetResult(3);

        var hasil = await validasi;
        Assert.Equal(valid, hasil == ValidationResult.Success);
    }

    private sealed class WaktuTetap : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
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
