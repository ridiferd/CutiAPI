# User Story #1024 â€“ API pengajuan cuti pegawai

**Sebagai** pegawai, **saya ingin** mengajukan cuti lewat API **agar** pengajuan tercatat
dan sisa cuti saya langsung dicek.

## Kriteria penerimaan
- [ ] `POST /api/cuti` menerima nama pegawai, tanggal mulai, dan jumlah hari; mengembalikan 201 + header Location.
- [ ] Jumlah hari 1â€“12; tanggal mulai tidak di masa lalu. Pelanggaran mengembalikan 400 (ValidationProblem).
- [ ] Sisa cuti dicek ke penyimpanan secara async (`ISisaCutiRepository`); jika tidak cukup, 400 dengan pesan sisa hari.
- [ ] Endpoint tercantum di dokumen OpenAPI (`/openapi/v1.json`).
- [ ] Tes unit/integrasi untuk kasus valid dan tidak valid di `tests/CutiApi.Tests`.

## Catatan teknis
- Gunakan Minimal API .NET 11, `AddValidation()` dan `AddOpenApi()`.
- Validasi async lewat atribut `[SisaCutiCukup]` turunan `AsyncValidationAttribute`.