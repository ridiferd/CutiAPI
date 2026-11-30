using System.ComponentModel.DataAnnotations;
using CutiApi.Validation;

namespace CutiApi.Models;

/// <summary>Pengajuan cuti pegawai (User Story #1024).</summary>
public record PengajuanCuti(
    int Id,
    [property: Required, StringLength(100, MinimumLength = 2)] string NamaPegawai,
    [property: TidakDiMasaLalu] DateOnly TanggalMulai,
    [property: Range(1, 12), SisaCutiCukup] int JumlahHari);