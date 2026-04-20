# 🎟️ Event Ticketing REST API

REST API ini merupakan implementasi tugas **LKM 1 – Pemrograman Antarmuka Aplikasi** yang bertujuan untuk membangun sistem backend berbasis API dengan konsep CRUD, relasi database, serta best practice seperti error handling dan soft delete.

---

## 👨‍💻 Informasi Mahasiswa

| Item | Isi |
|------|-----|
| Nama | Iqbal Rizaldi |
| NIM | 242410102052 |
| Kelas | PAA - A |

---

## 📌 Deskripsi Project

Project ini mengimplementasikan REST API untuk sistem **Event Ticketing**, yang memungkinkan pengguna untuk:

- Mengelola data event
- Mengelola user
- Mengelola tiket
- Melakukan transaksi (order)
- Mencari event berdasarkan keyword

Sistem ini dirancang menggunakan arsitektur terstruktur dengan pemisahan antara:

- **Models** → representasi tabel database
- **Contexts** → akses dan manipulasi database
- **Controllers** → endpoint API

---

## 🧠 Alasan Pemilihan Domain

Domain Event Ticketing dipilih karena:

- Memiliki relasi antar tabel yang jelas (User, Event, Ticket, Order)
- Mewakili kasus nyata dalam dunia industri
- Cocok untuk implementasi CRUD dan REST API secara lengkap

---

## ⚙️ Teknologi yang Digunakan

| Komponen | Teknologi |
|----------|-----------|
| Bahasa | C# |
| Framework | ASP.NET Core Web API |
| Database | PostgreSQL |
| Library DB | Npgsql |
| API Testing | Swagger |

---

## 🗄️ Struktur Database

Database terdiri dari 5 tabel utama:

- `users`
- `events`
- `tickets`
- `orders`
- `order_details`

### 🔗 Relasi

- **Event** → User (creator)
- **Ticket** → Event
- **Order** → User
- **Order Detail** → Order & Ticket

### ✨ Fitur Database

- Menggunakan Foreign Key
- Memiliki timestamp (`created_at` & `updated_at`)
- Menggunakan soft delete (`deleted_at`)
- Menggunakan index pada kolom tertentu

---

## 🚀 Cara Menjalankan Project

### 1. Clone Repository

```bash
git clone https://github.com/USERNAME/REPO_NAME.git
cd REPO_NAME
```

### 2. Setup Database
Buka PostgreSQL melalui pgAdmin, lalu import file:
Event_Ticketing_PAA.sql

### 3. Konfigurasi Connection String
Edit file appsettings.json:
```bash
json
"ConnectionStrings": {
  "WebApiDatabase": "Host=127.0.0.1;Port=5432;Database=event_ticketing;Username=postgres;Password=123"
}
```

### 4. Jalankan Project
```bash
dotnet run
```

### 5. Akses Swagger
Buka di browser:
https://localhost:7206/swagger

---

## 📡 Daftar Endpoint

### 🎫 Event

| Method | Endpoint | Keterangan |
|--------|----------|------------|
| GET | `/api/event` | Get semua event |
| GET | `/api/event/{id}` | Get detail event |
| POST | `/api/event` | Tambah event |
| PUT | `/api/event/{id}` | Update event |
| DELETE | `/api/event/{id}` | Hapus event |
| GET | `/api/event/search?keyword=` | Cari event |

### 👤 User (Soft Delete)

| Method | Endpoint | Keterangan |
|--------|----------|------------|
| GET | `/api/user` | Get user (tanpa yang sudah dihapus) |
| DELETE | `/api/user/{id}` | Soft delete user |

---

## 🧪 Contoh Response
✅ Success
```bash
json
{
  "status": "success",
  "data": [...]
}
```
❌ Error
```bash
json
{
  "status": "error",
  "message": "Data tidak ditemukan"
}
```

---

## 🔐 Keamanan
- Menggunakan parameterized query untuk mencegah SQL Injection
- Validasi input pada controller
- Error handling menggunakan try-catch

---

## ♻️ Soft Delete
Pada tabel users, digunakan konsep soft delete:
- Data tidak benar-benar dihapus dari database
- Kolom deleted_at akan diisi timestamp
- Data yang sudah dihapus tidak akan muncul di endpoint GET
- Data masih bisa digunakan untuk audit atau recovery

---

## 📁 Struktur Project
```bash
PAA_TM1/
│
├── Models/
├── Contexts/
├── Controllers/
├── Helpers/
├── appsettings.json
└── Program.cs
```

---

## 🎥 Video Presentasi
Link video presentasi:
👉 https://youtu.be/kPuCwuTvdLU
