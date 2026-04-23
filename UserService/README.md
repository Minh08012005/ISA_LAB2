# ISA_LAB2 - Project repository

Mô t? nhanh: Repo này ch?a hai project .NET (UserService và PostService). M?c tiêu .NET: 9

Quickstart (khi m?i clone):

1. Clone repo

git clone https://github.com/Minh08012005/ISA_LAB2.git
cd ISA_LAB2

2. (Tùy ch?n) Khoá SDK v?i `global.json` có s?n. N?u thi?u SDK 9, cài .NET 9.

3. Ch?y script thi?t l?p (PowerShell ho?c Bash):

# PowerShell
./scripts/setup.ps1

# Bash
./scripts/setup.sh

Scripts s? th?c hi?n `dotnet restore` và `dotnet build` cho c? hai project.

4. Ch?y project (ví d? dùng dotnet run):

dotnet run --project UserService/UserService.csproj
# ho?c
dotnet run --project PostService/PostService.csproj

5. Migrate DB (n?u có migrations trong project):

dotnet ef database update --project <ProjectWithMigrations>

L?u ý v? c?u hình và secrets:
- `appsettings.*.Development.json` ???c ignore. N?u c?n secrets, dùng `dotnet user-secrets` ho?c bi?n môi tr??ng.
- Thêm h??ng d?n chi ti?t trong README n?u repository c?n c?u hình ??c thù (DB, RabbitMQ, API keys).

H??ng d?n ?? ??y l?n ??u lên GitHub (n?u repo trên GitHub ?ã r?ng):

git init
git add .
git commit -m "Initial commit: add UserService and PostService"
git branch -M main
# Thêm remote (thay b?ng URL repo c?a b?n)
git remote add origin https://github.com/Minh08012005/ISA_LAB2.git
git push -u origin main

N?u ?ã l? commit file c?n ignore: ch?nh s?a `.gitignore` r?i ch?y:

git rm -r --cached .
git add .
git commit -m "Remove ignored files"
git push


--
T?p ?ã thêm t? ??ng: `.gitignore`, `global.json`, `scripts/setup.ps1`, `scripts/setup.sh`

N?u mu?n tôi có th?: t?o s?n remote trong git config (không th? push t? ?ây), ho?c thêm `.vscode` launch/tasks ?? debug nhanh.
