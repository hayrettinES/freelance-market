<div align="center">

# 🧰 İŞLİKÇİM · Freelance Market

**A service marketplace: providers post their services, customers send offers, and both sides close the deal in one place.**

![.NET](https://img.shields.io/badge/.NET-8-0c0702?style=for-the-badge&logo=dotnet&logoColor=ffb000)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-0c0702?style=for-the-badge&logoColor=ffb000)
![EF Core](https://img.shields.io/badge/EF_Core-SQL_Server-0c0702?style=for-the-badge&logoColor=ffb000)

</div>

```text
~$ ./islikcim --flow
  provider   post a service listing ─────────┐
  customer   browse by category ──► send offer ──► edit / withdraw
  provider   accept · reject  ◄──────────────┘
```

## ✨ Features
- **Sign up and log in** as a provider (*hizmet veren*) or a customer (*hizmet alan*).
- **Home feed:** service listings with category filter and search (moving, cleaning, painting, web design, 3D, …).
- **Provider panel:** create, edit and delete service listings, then accept or reject incoming offers.
- **Customer panel:** browse listings by category, send offers, then update or withdraw them.
- **Profile:** edit your own details.

## 🧱 Structure
```text
Controllers/
  HesapController    sign up · login · home feed (category + search) · logout
  PanelController    HizmetAlan (customer) · HizmetVeren (provider) · listings · offers · profile
Models/             Kullanici · IlanModel · IsIlanModel · TeklifModel · GirisModel
Views/Hesap/        AnaSayfa · Giris · Kayit
Views/Panel/        HizmetAlan · HizmetVeren
Data/ + Migrations/ EF Core, SQL Server (InitialCreate)
```

## 🚀 Run it
You need the **.NET 8 SDK** and **SQL Server LocalDB**, which comes with Visual Studio. The connection string in `appsettings.json` already points to `(localdb)\MSSQLLocalDB`.

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef database update                # creates FreelanceMarketDb
dotnet run
```

<div align="center"><sub>part of <a href="https://github.com/hayrettinES">hayrettinOS</a></sub></div>
