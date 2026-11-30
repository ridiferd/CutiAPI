using System.Collections.Concurrent;
using CutiApi.Models;

namespace CutiApi.Services;

public interface ISisaCutiRepository
{
    Task<int> GetSisaHariAsync(string namaPegawai, CancellationToken ct = default);
}

/// <summary>Pengganti database untuk demo. Pegawai tak dikenal diberi jatah 12 hari.</summary>
public sealed class InMemorySisaCutiRepository : ISisaCutiRepository
{
    private readonly ConcurrentDictionary<string, int> _sisa = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Budi Santoso"] = 12,
        ["Siti Rahma"] = 3,
        ["Andi Wijaya"] = 0,
    };

    public async Task<int> GetSisaHariAsync(string namaPegawai, CancellationToken ct = default)
    {
        await Task.Delay(20, ct); // simulasi panggilan database
        return _sisa.TryGetValue(namaPegawai, out var hari) ? hari : 12;
    }
}

public interface IPengajuanCutiRepository
{
    PengajuanCuti Tambah(PengajuanCuti p);
    PengajuanCuti? Cari(int id);
}

public sealed class InMemoryPengajuanCutiRepository : IPengajuanCutiRepository
{
    private readonly ConcurrentDictionary<int, PengajuanCuti> _data = new();
    private int _nextId;

    public PengajuanCuti Tambah(PengajuanCuti p)
    {
        var simpan = p with { Id = Interlocked.Increment(ref _nextId) };
        _data[simpan.Id] = simpan;
        return simpan;
    }

    public PengajuanCuti? Cari(int id) => _data.TryGetValue(id, out var p) ? p : null;
}