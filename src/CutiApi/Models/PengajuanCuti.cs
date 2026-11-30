using System.ComponentModel.DataAnnotations;
using CutiApi.Validation;

namespace CutiApi.Models;

/// <summary>Pengajuan cuti pegawai (User Story #1024).</summary>
public record PengajuanCuti(
    int Id,
    [property: Required(ErrorMessage = "Nama pegawai wajib diisi."),
     StringLength(100, MinimumLength = 2, ErrorMessage = "Nama pegawai harus terdiri dari 2 sampai 100 karakter.")] string NamaPegawai,
    [property: TidakDiMasaLalu] DateOnly TanggalMulai,
    [property: Range(1, 12, ErrorMessage = "Jumlah hari harus antara 1 sampai 12."), SisaCutiCukup] int JumlahHari);