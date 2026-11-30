# CutiDemo â€“ Demo .NET 11 Web API + Azure Boards + GitHub Copilot

Minimal API pengajuan cuti pegawai dengan validasi bawaan .NET 11, validasi async
(cek sisa cuti), dan dokumen OpenAPI 3.2.

## Menjalankan lokal
Butuh .NET 11 SDK (get.dot.net/11).
    dotnet restore
    dotnet test
    dotnet run --project src/CutiApi
- POST http://localhost:5080/api/cuti  (contoh body di src/CutiApi/CutiApi.http)
- GET  http://localhost:5080/openapi/v1.json

## Unggah ke Azure DevOps (Azure Repos)
1. Repos > New repository > CutiDemo (tanpa README).
2. Di folder CutiDemo:
    git init -b main
    git add .
    git commit -m "Initial commit: CutiDemo .NET 11"
    git remote add origin https://dev.azure.com/<org>/<project>/_git/CutiDemo
    git push -u origin main
3. Pipelines > New pipeline > Azure Repos Git > CutiDemo > Existing YAML > /azure-pipelines.yml

## Demo Copilot dari Azure Boards
Fitur "Create pull request with GitHub Copilot" membutuhkan kode di GitHub:
1. Push juga ke GitHub, 2. hubungkan project Azure DevOps ke repo GitHub (GitHub App),
3. aktifkan Copilot coding agent, 4. buat User Story dari docs/work-item-1024.md.
Tip: hapus endpoint POST dan folder Validation/ di branch demo agar Copilot yang menulisnya.

Kode contoh untuk demo, bukan produksi (data disimpan di memori).