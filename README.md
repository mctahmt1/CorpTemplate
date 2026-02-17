# CorpTemplate (.NET 9 Kurumsal Modular Monolith)

Bu repo, kurumsal projeler icin Clean Architecture tabanli baslangic iskeletidir:

- .NET 9 Web API (Controllers)
- Modular monolith katmanlari: `Api`, `Application`, `Domain`, `Infrastructure`
- Custom JWT auth (ASP.NET Core Identity yok)
- EF Core Code First + Migrations
- MediatR + FluentValidation pipeline
- Global `ApiResponse` envelope + merkezi exception handling
- JSON localization + kosullu dil prefix route davranisi
- Admin UI (Razor Pages) + API baglantili yonetim ekranlari

## Cozum Yapisi

```text
CorpTemplate.sln
src/
  CorpTemplate.Api
  CorpTemplate.Application
  CorpTemplate.Domain
  CorpTemplate.Infrastructure
ui/
  admin
```

## Kurulum

### Tek Komutla Calistirma (Onerilen)

Veritabani update + API + Admin UI tek komutla:

```powershell
.\tools\run-all.ps1
```

Bu komut sirasiyla:
- restore
- build
- `dotnet ef database update`
- API ve Admin UI'yi ayri pencerelerde baslatma

Web projesi eklendiginde:

```powershell
.\tools\run-all.ps1 -WebProject "ui/web/Web.csproj"
```

### Manuel Kurulum

1. Paketleri geri yukle:

```bash
dotnet restore CorpTemplate.sln
```

2. Derle:

```bash
dotnet build CorpTemplate.sln -c Release
```

3. Migration olustur:

```bash
dotnet tool run dotnet-ef migrations add InitialCreate -p src/CorpTemplate.Infrastructure -s src/CorpTemplate.Api
```

4. Veritabani guncelle:

```bash
dotnet tool run dotnet-ef database update -p src/CorpTemplate.Infrastructure -s src/CorpTemplate.Api
```

5. API calistir:

```bash
dotnet run --project src/CorpTemplate.Api/CorpTemplate.Api.csproj
```

6. Admin UI calistir:

```bash
dotnet run --project ui/admin/Admin.csproj --launch-profile https
```

## API Ozeti

### Auth endpointleri

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `POST /api/auth/forgot-password`
- `POST /api/auth/reset-password`

Forgot Password guvenlik davranisi:
- Email var/yok fark etmeksizin ayni basari mesaji doner.
- Kisa surede tekrar istekler basic throttling ile engellenir.

### Users endpointleri

- `POST /api/users`
- `GET /api/users/{id}`
- `GET /api/users?page=1&pageSize=20&sort=name_desc`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`

### Admin Localization endpointleri

- `GET /api/admin/settings/localization`
- `PUT /api/admin/settings/localization`

### Profile endpointleri

- `GET /api/profile/me`
- `PUT /api/profile/me`
- `PUT /api/profile/me/password`

`PUT` cevabinda `RestartRequired=true` doner.

Not:

- Dil ayarlari admin tarafindan degistirildiginde route prefix davranisinin (prefix var/yok) etkili olmasi icin uygulama yeniden baslatilmalidir.

## Admin UI Sayfalari

- `/admin/login`
- `/admin/forgot-password`
- `/admin/reset-password`
- `/admin` (dashboard)
- `/admin/users`
- `/admin/users/{id}`
- `/admin/settings/localization`
- `/admin/profile`

Admin UI, JWT tokeni session/cookie uzerinden saklar ve permission claimlerine gore menuleri/sayfalari filtreler.

## Admin UI API Baglantisi

`ui/admin/appsettings*.json`:

```json
"Api": {
  "BaseUrl": "https://localhost:7135",
  "BasePath": "/api"
}
```

Eger API cok dilli prefix modunda calisiyorsa (`/tr/api` gibi), `BasePath` degeri ona gore guncellenmelidir (ornegin `"/tr/api"`).

## Admin Seed + Email/Reset Ayarlari (API)

`src/CorpTemplate.Api/appsettings.json`:

```json
"AdminSeed": {
  "Email": "admin@local.test",
  "Password": "ChangeMe123!",
  "DisplayName": "System Admin"
},
"PasswordReset": {
  "TokenExpiryMinutes": 60,
  "MinRequestIntervalSeconds": 120,
  "ResetUrlTemplate": "https://localhost:5271/admin/reset-password?email={{email}}&token={{token}}",
  "AppName": "CorpTemplate"
},
"Email": {
  "Provider": "Console",
  "Host": "smtp.example.com",
  "Port": 587,
  "Username": "",
  "Password": "",
  "FromName": "CorpTemplate",
  "FromEmail": "no-reply@corp-template.local",
  "UseSsl": true,
  "FilePickupPath": "logs/emails",
  "TemplatesPath": "../templates/emails"
}
```

Notlar:
- `AdminSeed` kullanicisi API startup sirasinda idempotent sekilde olusturulur/validate edilir.
- `Email.Provider` degeri: `Smtp`, `Console`, `FilePickup`.
- HTML email template dosyalari: `templates/emails/`.

## Template Olarak Kullanma (`dotnet new`)

Bu repo artik template olarak kurulabilir.

### 1) Lokal template kurulumu

```bash
dotnet new install .
```

### 2) Yeni proje uretimi

```bash
dotnet new corpmono -n MyCompany.Platform
```

Opsiyonel:

```bash
dotnet new corpmono -n MyCompany.Platform --includeAdminUi false
```

`shortName` kullanimi:

```bash
dotnet new <shortName> -n <ProjectName>
```

Bu template icin:

```bash
dotnet new corpmono -n <ProjectName>
```

### 3) Uretilen projede test adimlari

```bash
dotnet restore
dotnet build -c Release
dotnet run --project src/<ProjectName>.Api/<ProjectName>.Api.csproj
dotnet run --project ui/admin/Admin.csproj --launch-profile https
```

## Notlar

- Varsayilan kayit rol atamasi `User` olarak yapilir.
- Access token expiry bilgisi `TokenService` uzerinden tek kaynaktan yonetilir.
- Controller katmaninda business logic tutulmaz; MediatR command/query handlerlari kullanilir.
