# WAYS — Dokumentasi Proyek (UCP 3 Pengembangan Game)

## 1. Ringkasan Proyek
* **Judul Game:** WAYS
* **Genre:** Simulasi / Micro-Management / Arcade
* **Dimensi & Perspektif:** 2D Top-Down
* **Mode Permainan:** Single-Player, Real-Time
* **Tujuan:** Memenuhi tugas akhir / UCP 3 mata kuliah Pengembangan Game dengan menerapkan seluruh konsep wajib Unity secara bersih, modular, dan mudah dijelaskan saat ujian interview.

### Konsep Singkat
Pemain berperan sebagai **pengatur lampu lalu lintas** di persimpangan jalan. Kendaraan datang secara terus-menerus dari setiap jalur masuk pada **2 pilihan map** yang terinspirasi dari lalu lintas Indonesia (lajur kiri):
1. **`Three-ways` (Pertigaan):** Persimpangan 3 arah dengan 3 lampu lalu lintas (Kiri, Kanan, dan Bawah). Kendaraan dari kiri/kanan dapat lurus atau berbelok ke bawah, sedangkan kendaraan dari bawah dapat berbelok ke kiri atau ke kanan.
2. **`Four-ways` (Bundaran Tugu):** Persimpangan 4 arah berbentuk bundaran (mengambil referensi **Bundaran Tugu Yogyakarta**), di mana jalan utama Barat–Timur memiliki **2 lajur** dan jalan Utara–Selatan memiliki **1 lajur**. Kendaraan wajib mengikuti arus bundaran searah jarum jam untuk menuju persimpangan tujuan tanpa memotong jalur.

Pemain harus mengatur pergantian lampu merah dan hijau di waktu yang tepat agar:
1. Kendaraan tidak saling bertabrakan di persimpangan maupun di dalam bundaran.
2. Kendaraan tidak mengantre terlalu lama hingga kehilangan kesabaran.
3. Sebanyak mungkin kendaraan berhasil melewati persimpangan dengan selamat untuk mencetak skor tertinggi.

---

## 2. Core Gameplay Loop
1. **Spawn (4 Jenis Kendaraan):** Kendaraan muncul secara berkala dari tiap titik masuk dengan 4 tipe berbeda:
   * **Motor:** Kecil dan cepat (lincah, cepat mendekati kendaraan di depannya).
   * **Mobil:** Ukuran dan kecepatan normal (standar lalu lintas).
   * **Truk:** Lebih besar dan lambat (membutuhkan waktu lebih lama untuk melintasi persimpangan/bundaran).
   * **Ambulans Prioritas:** Muncul berkala dengan sirine merah-biru berkedip dan SFX sirine saat masuk; dapat **menerobos lampu merah** serta **menyalip kendaraan searah** di depannya, dan meloloskannya memberi **+3 Skor dasar** serta memulihkan **+1 Nyawa** (jika berkurang).
2. **Kontrol Lampu:** Pemain mengklik lampu lalu lintas (atau menekan tombol keyboard `1/2/3/4` atau `W/A/S/D`) untuk mengubah status lampu antara **Merah (Stop)** dan **Hijau (Jalan)**.
3. **Antrean & Kesabaran:** Kendaraan yang berhenti di lampu merah akan mengantre rapi di belakang kendaraan depannya. Jika menunggu terlalu lama, indikator kesabaran habis → kendaraan membunyikan klakson dan mengurangi nyawa/kesempatan.
4. **Skor, Kondisi Menang & Kalah (*Rush Hour Shift*):**
   * Kendaraan melewati zona keluar dengan selamat → `+Skor`.
   * **Menang (Shift Cleared):** Pemain berhasil bertahan hingga **timer shift habis** (90 detik) dengan nyawa masih tersisa (`> 0`).
   * **Kalah (Game Over):** Nyawa habis (`0`) akibat tabrakan antar kendaraan di persimpangan/bundaran atau terlalu banyak kendaraan kehabisan kesabaran mengantre.
5. **Combo & Fase Jam Sibuk (*Rush Hour*):** Kendaraan yang lolos beruntun tanpa tabrakan/marah menaikkan *Combo Multiplier* (`x1` → `x2` → `x3`), dan pada **30 detik terakhir** game memasuki fase **Jam Sibuk** dengan interval spawn lebih cepat.

---

## 3. Pemetaan Kriteria Wajib UCP 3

| Kriteria | Implementasi di Traffic Chaos |
| :--- | :--- |
| **a. Player Input** | Klik mouse pada lampu lalu lintas / tombol keyboard (`1-4` atau `WASD`) untuk toggle lampu, serta `Esc` untuk Pause. |
| **b. Trigger / Collider** | • `Trigger` zona henti sebelum perempatan (cek status lampu).<br>• `Collider / Sensor` depan kendaraan untuk menjaga jarak antrean.<br>• `Collider` badan kendaraan untuk deteksi tabrakan.<br>• `Trigger` zona keluar jalan untuk menambah skor. |
| **c. Instantiate & Destroy** | `Instantiate` prefab kendaraan dari 4 titik spawn; `Destroy` kendaraan saat keluar layar atau setelah tabrakan. |
| **d. Perpindahan & Perubahan Object** | Perpindahan kendaraan dengan `Transform` / gerak linear; perubahan warna sprite lampu (Merah/Hijau) dan indikator kesabaran kendaraan. |
| **e. Physics** | Penggunaan `Rigidbody2D` dan `BoxCollider2D` untuk deteksi tabrakan/trigger (dan opsi pergerakan berbasis `linearVelocity`). |
| **f. Audio** | BGM latar, SFX klik ganti lampu, SFX klakson saat macet, SFX skor bertambah, dan SFX tabrakan. |
| **g. Coroutine** | Mengatur countdown awal permainan (`3, 2, 1, GO!`), siklus spawn kendaraan (`WaitForSeconds`), penghitung waktu kesabaran/klakson, serta efek getar kamera saat tabrakan. |
| **h. User Interface (UI)** | Main Menu (Pilih Map `Three-ways` / `Four-ways`, High Score & status Cleared per map, Slider Volume, Panel Cara Main, Quit), Gameplay HUD (Total Skor, Timer Shift, Nyawa, Pause Panel), dan Result/Game Over Screen (Status Menang/Kalah, Skor Akhir, High Score, Retry, Main Menu). |
| **i. Scene Flow** | `MainMenu` (pilih map `Three-ways` / `Four-ways`) → `Gameplay_ThreeWays` / `Gameplay_FourWays` → `GameOver`. |
| **j. Data Persistence** | Auto-Save & Auto-Load **High Score per map**, **status Map Cleared**, dan **Volume Audio** menggunakan `PlayerPrefs` (atau JSON) agar tetap tersimpan saat aplikasi ditutup dan dibuka kembali. |

---

## 4. Environment & Tech Stack
* **Game Engine:** Unity 6 (`6000.6.0f1`)
* **Bahasa Pemrograman:** C#
* **Sistem Input:** Unity Input System (`Assets/InputSystem_Actions.inputactions`)
* **Modul Unity Utama:** `Physics2D`, `UI` / `UIElements`, `Audio`, `Animation`, `ParticleSystem`
* **IDE:** Visual Studio (`Tugas-Akhir.slnx`)
* **OS Pengembangan:** Windows
* **Version Control:** Git + GitHub (commit & push otomatis per fitur/perubahan oleh AI Agent sesuai aturan `AGENTS.md`, atau manual via GitHub Desktop jika diperlukan)
* **Repository GitHub:** https://github.com/YudhaPutraRamadhan/Ways-game.git
* **Target Publish:** Windows Desktop (`.exe`)

---

## 5. Struktur Folder Proyek

```text
Tugas-Akhir-GameDev/
├── Assets/
│   ├── Audio/              # BGM dan SFX (klik lampu, klakson, skor, crash)
│   ├── Materials/          # Material / PhysicsMaterial2D (jika diperlukan)
│   ├── Prefabs/            # Prefab kendaraan, lampu lalu lintas, efek crash
│   ├── Scenes/             # MainMenu.unity, Gameplay_ThreeWays.unity, Gameplay_FourWays.unity, GameOver.unity
│   ├── Scripts/
│   │   ├── Core/           # GameManager.cs, AudioManager.cs, SaveManager.cs
│   │   ├── Gameplay/       # TrafficLight.cs, StopZone.cs, TrafficRoute.cs, CarController.cs, CarSpawner.cs, DespawnZone.cs
│   │   └── UI/             # MainMenuUI.cs, GameplayHUD.cs, GameOverUI.cs
│   ├── Sprites/            # Aset 2D sederhana (jalan, mobil, lampu, ikon UI)
│   └── InputSystem_Actions.inputactions
├── Packages/               # Konfigurasi package Unity (manifest.json)
├── ProjectSettings/        # Pengaturan build, input, tags/layers, physics2D
├── project.md              # Dokumentasi proyek & roadmap ini
└── AGENTS.md               # Aturan dan pedoman kerja asisten AI
```

---

## 6. Rencana Arsitektur Script Utama
* **`TrafficLight.cs`** — Menyimpan status lampu (Merah/Hijau), menerima input klik/keyboard, mengubah warna visual lampu, dan memicu event SFX klik.
* **`StopZone.cs`** — Trigger garis henti sebelum persimpangan yang menghubungkan kendaraan ke `TrafficLight` pasangannya.
* **`TrafficRoute.cs`** — Mengumpulkan daftar waypoint rute (lurus, belok pertigaan, putaran bundaran) dan tipe arah sein (`TurnIntent`).
* **`CarController.cs`** — Mengatur pergerakan kendaraan mengikuti rute **Waypoint** (untuk belok pertigaan & putaran bundaran), deteksi lampu merah di zona stop, deteksi kendaraan di depan (antrean), deteksi tabrakan, dan Coroutine kesabaran/klakson.
* **`CarSpawner.cs`** — Menjalankan Coroutine untuk `Instantiate` variasi prefab kendaraan dari titik-titik spawn tiap map dengan rute waypoint yang sesuai dan eskalasi kecepatan.
* **`DespawnZone.cs`** — Trigger di ujung jalur keluar untuk menambah skor ke `GameManager` dan `Destroy` kendaraan.
* **`GameManager.cs`** — Mengelola state game (Playing, Paused, GameOver), skor, nyawa, dan transisi antar scene.
* **`AudioManager.cs`** — Singleton pengelola BGM & SFX beserta pengaturan volume.
* **`SaveManager.cs`** — Menangani penyimpanan dan pembacaan *High Score* serta *Volume* (`PlayerPrefs`).

---

## 7. Opsi Alur Pembuatan Scene & Elemen Unity
Pembuatan Scene, Prefab, dan susunan GameObject di Unity dapat dilakukan menggunakan salah satu dari 3 opsi berikut sesuai kebutuhan dan kapabilitas tools yang tersedia:

1. **Opsi 1 — Manual di Unity Editor (Dipandu AI):**
   Developer membuat Scene, menyusun objek di Hierarchy, mengatur Collider/Inspector, dan memasang script secara manual dengan panduan langkah demi langkah dari AI, sementara AI berfokus menulis script C#. *(Sangat membantu pemahaman langsung untuk ujian Interview).*
2. **Opsi 2 — Otomatisasi via Unity Editor Script (`Assets/Editor/`):**
   AI membuatkan script Editor (`MenuItem`) yang memunculkan tombol di menu toolbar Unity. Saat diklik, Unity Editor sendiri yang secara otomatis dan aman meng-generate Scene, layout perempatan, objek, dan komponennya.
3. **Opsi 3 — Pembuatan Langsung ke Unity oleh AI Agent:**
   Apabila AI Agent memiliki akses/integrasi langsung ke Unity Editor (misalnya melalui Unity MCP atau tooling sejenis), AI Agent dapat langsung membuat dan mengatur elemen-elemen Scene di dalam Unity tanpa perantara manual.

---

## 8. Feature Roadmap & Milestone

### Milestone 1 — Setup Proyek, Scene Map & Mekanik Inti
- [x] Membuat struktur folder di dalam `Assets/`.
- [x] Membuat 4 Scene (`MainMenu`, `Gameplay_ThreeWays`, `Gameplay_FourWays`, `GameOver`) dan mendaftarkannya di Build Settings.
- [x] Menyusun layout 2 map (`Three-ways` 3 lampu & `Four-ways` bundaran 2 lajur Barat–Timur + 1 lajur Utara–Selatan) beserta rute waypoint dan bangunan dekorasi.
- [x] Mengimplementasikan `TrafficLight.cs`, `StopZone.cs`, `TrafficRoute.cs` (input klik/keyboard + perubahan warna Merah/Hijau + rute waypoint).
- [x] Mengimplementasikan `CarController.cs` (gerak mengikuti waypoint, berhenti di lampu merah, antre adaptif di belakang kendaraan depan).

### Milestone 2 — Spawner, Variasi Kendaraan, Tabrakan, Kesabaran & Skor
- [x] Mengimplementasikan `CarSpawner.cs` dengan `Coroutine` + `Instantiate` dari tiap titik spawn.
- [x] Membuat 3 variasi prefab kendaraan (**Motor** cepat, **Mobil** normal, **Truk** lambat) dengan ukuran dan kecepatan berbeda.
- [x] Mengimplementasikan `DespawnZone.cs` (`Trigger` → `+Skor` & `Destroy`).
- [x] Mengimplementasikan deteksi tabrakan antar kendaraan (`Collider2D`) dan sistem nyawa.
- [x] Menambahkan Coroutine kesabaran (indikator visual + klakson + penalti jika kendaraan terlalu lama menunggu) dan lampu sein.

### Milestone 3 — Game Loop, UI & Scene Flow
- [x] Mengimplementasikan `GameManager.cs` (skor, timer shift, nyawa, pause, camera shake, win/game over).
- [x] Membuat Scene `MainMenu` (Judul, Pilih Map, High Score, Slider Volume, Cara Main, Quit).
- [x] Membuat HUD di Scene `Gameplay_ThreeWays` & `Gameplay_FourWays` menggunakan Prefab `GameplayHUD` (Skor, Waktu, Nyawa, Tombol Pause & Panel Pause).
- [x] Membuat Scene `GameOver` (Status Menang/Kalah, Skor Akhir, High Score, Retry, Kembali ke Main Menu).
- [x] Mendaftarkan seluruh scene ke Build Settings.

### Milestone 4 — Audio & Data Persistence
- [x] Mengimplementasikan `AudioManager.cs` (BGM loop + SFX lampu, klakson, skor, tabrakan).
- [x] Menghubungkan Slider Volume di UI ke `AudioManager`.
- [x] Mengimplementasikan `SaveManager.cs` untuk Auto-Save/Auto-Load `HighScore`, status `Cleared`, dan `Volume`.

### Milestone 5 — Balancing, Verifikasi UCP 3 & Publish
- [x] Balancing kecepatan spawn, kecepatan kendaraan + sensor 3-ray (`BUG-01`), geometri bundaran 2 lajur `FourWays` (`BUG-02`), dan total skor HUD (`BUG-03`).
- [x] Menambahkan fitur **Start Countdown (`3, 2, 1, GO!`)**, **Ambulans Prioritas** (sirine merah-biru + `+3 Skor` & `+1 Nyawa`), **Combo Multiplier (`x1–x3`)**, dan fase **Jam Sibuk (30 detik terakhir)**, serta rebranding ke **WAYS**.
- [x] Verifikasi menyeluruh seluruh checklist kriteria UCP 3 (poin 6a–6j) melalui *full playthrough* di Unity.
- [x] Build versi publish (`Build/WAYS.exe` untuk Windows Desktop 64-bit — sukses via Unity CLI, siap uji coba langsung oleh developer).
- [ ] Persiapan ringkasan kode untuk ujian Interview.
