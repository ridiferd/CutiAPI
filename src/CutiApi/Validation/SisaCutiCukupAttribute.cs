using System.ComponentModel.DataAnnotations;
using CutiApi.Models;
using CutiApi.Services;

namespace CutiApi.Validation;

/// <summary>
/// Validasi async .NET 11: cek ke penyimpanan (mis. database) apakah sisa cuti pegawai cukup.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class SisaCutiCukupAttribute : AsyncValidationAttribute
{
    public SisaCutiCukupAttribute()
        : base("Sisa cuti tidak cukup untuk jumlah hari yang diajukan.") { }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        return ValidationResult.Success;
    }

    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        if (value is not int jumlahHari || context.ObjectInstance is not PengajuanCuti p ||
            string.IsNullOrWhiteSpace(p.NamaPegawai))
            return ValidationResult.Success;

        var store = (ISisaCutiRepository?)context.GetService(typeof(ISisaCutiRepository))
            ?? throw new InvalidOperationException("Repository sisa cuti belum terdaftar.");

        var sisa = await store.GetSisaHariAsync(p.NamaPegawai, cancellationToken);
        return jumlahHari > sisa
            ? new ValidationResult($"Sisa cuti {p.NamaPegawai} tinggal {sisa} hari.",
                                   [context.MemberName ?? nameof(PengajuanCuti.JumlahHari)])
            : ValidationResult.Success;
    }
}