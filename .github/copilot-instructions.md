# Panduan untuk GitHub Copilot

- Proyek ini menargetkan **.NET 11** (`net11.0`) dan C# terbaru.
- Gunakan **Minimal APIs**, bukan controller MVC.
- Validasi memakai DataAnnotations + `builder.Services.AddValidation()`; cek yang butuh I/O
  ditulis sebagai `AsyncValidationAttribute`, jangan memblokir dengan `.Result`.
- Kembalikan `TypedResults` dan beri `WithName`/`WithSummary` pada setiap endpoint agar muncul rapi di OpenAPI.
- Setiap perubahan perilaku wajib disertai tes di `tests/CutiApi.Tests` (xUnit + WebApplicationFactory).
- Nama domain dan pesan galat dalam Bahasa Indonesia.
- Pastikan `dotnet build` dan `dotnet test` lulus sebelum menandai PR siap direview.