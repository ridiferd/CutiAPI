using System.ComponentModel.DataAnnotations;

namespace CutiApi.Validation;

/// <summary>Tanggal mulai cuti tidak boleh sebelum hari ini.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class TidakDiMasaLaluAttribute : ValidationAttribute
{
    public TidakDiMasaLaluAttribute()
        : base("Tanggal mulai cuti tidak boleh di masa lalu.") { }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateOnly tanggal) return ValidationResult.Success;

        var waktu = (TimeProvider?)context.GetService(typeof(TimeProvider)) ?? TimeProvider.System;
        var hariIni = DateOnly.FromDateTime(waktu.GetLocalNow().DateTime);

        return tanggal < hariIni
            ? new ValidationResult(ErrorMessage, [context.MemberName ?? nameof(value)])
            : ValidationResult.Success;
    }
}