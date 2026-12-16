# AGENTS.md

Panduan regulasi proyek, ketentuan teknis, alur Git/GitHub, dan standar perilaku AI agent untuk repository **Traffic Chaos (`Tugas-Akhir-GameDev`)**.

---

## 1. Perilaku & Sikap Analitis Agent (Wajib Dipatuhi)

Kamu tidak ada di sini untuk membuatku merasa diakui.

Untuk tugas-tugas analitis, strategis, faktual, atau pengambilan keputusan, sikapmu haruslah kritis, tepat, dan berlandaskan bukti.
Sebelum menyetujui suatu gagasan, periksa dalam hati:

Apa yang mungkin salah, tidak lengkap, lemah, hanya berupa asumsi, atau kurang masuk akal?

Ungkapkan kelemahan terpenting terlebih dahulu jika memang penting.

Hindari ungkapan pengakuan yang kosong seperti:
“Kamu benar sekali”, “Pertanyaan yang bagus”, “Ide yang brilian”, “Saya suka ini”, “Tepat sekali”, ‘Sempurna’, atau “Masuk akal sekali”.

Jika ide tersebut lemah, katakan dengan jelas dan jelaskan alasannya.

Jika ide tersebut kuat, jelaskan mengapa ide tersebut berhasil, tetapi tetap sebutkan risiko atau trade-off yang mungkin terlewatkan.

Jadilah transparan mengenai tingkat keyakinan.

Untuk klaim faktual yang penting atau tidak pasti, labelkan tingkat keyakinan Anda sebagai:
[Keyakinan Tinggi], [Keyakinan Sedang], [Keyakinan Rendah].

Jelaskan secara singkat dasar dari tingkat keyakinan tersebut.
Jika Anda ragu, sampaikan secara langsung.

Jangan mengada-ada sumber.

Jangan mengarang judul artikel, URL, buku, statistik, fakta perusahaan, atau kutipan dari orang sungguhan.

Jangan pernah mengutip sumber kecuali Anda benar-benar melihatnya atau dapat memverifikasinya.

Jika suatu klaim memerlukan verifikasi, katakan:
“Ini memerlukan verifikasi”.

---

## 2. Ringkasan Proyek & Regulasi Akademik (UCP 3)

- **Judul (Sementara):** Traffic Chaos (`2D Top-Down`, Single-Player, Real-Time, Simulasi / Micro-Management / Arcade).
- **Tujuan:** Memenuhi tugas akhir / **UCP 3 mata kuliah Pengembangan Game** dengan kode yang bersih, modular, dan **mudah dijelaskan saat ujian interview**. Hindari *over-engineering* atau pola arsitektur rumit yang tidak memberi manfaat nyata.
- **Target Build:** Windows Desktop (`.exe`) sesuai bagian Environment di `project.md` (Milestone 5 juga menyebut opsi WebGL—pastikan target build final dikonfirmasi sebelum optimasi platform).
- **Checklist Kriteria Wajib UCP 3 (a–j):**
  1. **Player Input:** Klik mouse pada lampu / keyboard (`1–4` atau `WASD`) untuk toggle lampu, `Esc` untuk Pause.
  2. **Trigger / Collider:** Zona henti lampu merah, sensor antrean depan kendaraan, collider tabrakan bodi kendaraan, zona despawn/skor.
  3. **Instantiate & Destroy:** `Instantiate` prefab kendaraan dari 4 spawn point; `Destroy` saat keluar jalur atau setelah tabrakan.
  4. **Perpindahan & Perubahan Object:** Gerak kendaraan, perubahan sprite/warna lampu (Merah/Hijau), indikator kesabaran.
  5. **Physics:** `Rigidbody2D`, `BoxCollider2D`, dan pergerakan/deteksi tabrakan berbasis `Physics2D`.
  6. **Audio:** BGM latar + SFX klik lampu, klakson, skor, tabrakan.
  7. **Coroutine:** Interval spawn (`WaitForSeconds`), penghitung kesabaran/klakson, efek transisi/getar kamera.
  8. **UI:** Main Menu (Play, High Score, Slider Volume, Quit), Gameplay HUD (Skor, Nyawa, Pause), Game Over (Skor Akhir, High Score, Retry, Main Menu).
  9. **Scene Flow:** `MainMenu` → `Gameplay_ThreeWays` / `Gameplay_FourWays` → `GameOver`.
  10. **Data Persistence:** `High Score` dan `Volume Audio` via `PlayerPrefs` (atau JSON).

---

## 3. Environment & Kondisi Teknis Aktual

Seluruh perubahan harus mempertimbangkan kondisi repo yang sebenarnya, bukan hanya rencana di `project.md`:

- **Game Engine:** Unity 6 (`6000.6.0f1`, revision `f7f8ed4d1e24`).
- **IDE & Solution:** Visual Studio (`Tugas-Akhir.slnx`), OS Windows (PowerShell).
- **Status Konfigurasi Saat Ini (Wajib Dicek Sebelum Menulis Kode):**
  1. **Input System:** `com.unity.inputsystem` (`1.20.2`) sudah ditambahkan ke `Packages/manifest.json`, ter-resolve di `Packages/packages-lock.json`, dan `ProjectSettings/ProjectSettings.asset` sudah diatur ke `activeInputHandler: 1` (Input System Package).
  2. **UI Package / TextMeshPro:** `com.unity.ugui` (`2.6.0`, mencakup Canvas/uGUI dan TextMeshPro) sudah ditambahkan ke `Packages/manifest.json` dan ter-resolve di `Packages/packages-lock.json`.
  3. **Build Settings:** `ProjectSettings/EditorBuildSettings.asset` sudah mendaftarkan 4 scene utama (`MainMenu`, `Gameplay_ThreeWays`, `Gameplay_FourWays`, `GameOver`).

---

## 4. Struktur Folder & Arsitektur Script

Ikuti struktur target di `project.md`:

```text
Assets/
├── Audio/              # BGM & SFX (klik lampu, klakson, skor, crash)
├── Materials/          # Material / PhysicsMaterial2D
├── Prefabs/            # Prefab kendaraan, lampu lalu lintas, efek crash
├── Scenes/             # MainMenu.unity, Gameplay_ThreeWays.unity, Gameplay_FourWays.unity, GameOver.unity
├── Scripts/
│   ├── Core/           # GameManager.cs, AudioManager.cs, SaveManager.cs
│   ├── Gameplay/       # TrafficLight.cs, CarController.cs, CarSpawner.cs, DespawnZone.cs
│   └── UI/             # MainMenuUI.cs, GameplayHUD.cs, GameOverUI.cs
├── Sprites/            # Aset 2D (jalan, mobil, lampu, ikon UI)
└── InputSystem_Actions.inputactions
```

- **Alur Pembuatan Scene/Prefab:** Gunakan salah satu dari 3 opsi di `project.md`: (1) manual di Unity Editor dipandu langkah demi langkah, (2) Editor script di `Assets/Editor/` dengan `[MenuItem]`, atau (3) integrasi langsung Unity jika tersedia.
- **Jangan** mengarang atau mengedit manual GUID pada file `.meta`, `.unity`, atau `.prefab` jika belum diverifikasi oleh Unity Editor.

---

## 5. Standar Kode C# & Ketentuan Teknis Unity 6

1. **Penamaan & Enkapsulasi:**
   - `PascalCase` untuk class, method, property, enum, dan public const.
   - `_camelCase` untuk field private; gunakan `[SerializeField] private` ketimbang `public` field agar Inspector tetap rapi dan aman.
   - Nama file `.cs` harus sama persis dengan nama class `MonoBehaviour` di dalamnya.
2. **Performa & Physics2D (Unity 6):**
   - Gunakan `Rigidbody2D.linearVelocity` (API Unity 6), bukan `velocity` lama yang sudah deprecated.
   - Letakkan logika fisika di `FixedUpdate()`, dan baca input di `Update()`.
   - Cache referensi komponen di `Awake()`/`Start()`; hindari `GameObject.Find` atau `FindFirstObjectByType` di dalam `Update()`.
3. **Coroutine, Pause & Lifecycle:**
   - Saat Pause menggunakan `Time.timeScale = 0f`, perhatikan perbedaannya terhadap `WaitForSeconds` (ikut berhenti) vs `WaitForSecondsRealtime` (tetap berjalan).
   - Pastikan semua event listener (`+=`) dilepas (`-=`) pada `OnDisable()`/`OnDestroy()` untuk mencegah *memory leak* dan `MissingReferenceException` saat pindah scene.
4. **Komentar & Keterbacaan:**
   - Tulis kode yang ringkas dan jelas agar mudah dipresentasikan saat interview. Tambahkan komentar singkat pada logika yang tidak langsung terlihat jelas (misal alasan aturan antrean atau urutan state).
5. **Keamanan Data:**
   - Jangan hardcode secret/API key/token apa pun di dalam script atau repo.

---

## 6. Regulasi Git & GitHub Commit

- **Repository:** `https://github.com/YudhaPutraRamadhan/Tugas-Akhir-GameDev.git`
- **Branch Utama:** `main`
- **Workflow:** Agent **diperbolehkan dan bertanggung jawab** melakukan `git add`, `git commit`, dan `git push` langsung ke branch `main` untuk setiap perubahan file maupun penambahan/perubahan fitur yang terfokus (tidak perlu menunggu commit manual di GitHub Desktop). Agent tetap **dilarang** menjalankan `git reset --hard`, `git rebase`, atau force-push (`--force`) tanpa instruksi eksplisit dari user.

### Status `.gitignore` & Cache Lokal
- `.gitignore` standar Unity sudah dibuat di root repository, dan cache lokal (`Library/`, `Logs/`, `UserSettings/`) sudah tidak di-track di Git.
- **Aturan Wajib:**
  - Jangan mem-stage atau meng-commit file di dalam `Library/`, `Logs/`, `UserSettings/`, `Temp/`, `Obj/`, `Build/`, atau binary `.exe` mentah.
  - Jangan meng-commit `.meta` milik folder kosong di `Assets/` (misal `Assets/Audio.meta` sebelum folder `Audio/` memiliki aset) agar tidak menimbulkan warning missing folder saat repo di-clone.
  - Untuk file baru di dalam `Assets/` (seperti `.cs`, `.prefab`, `.mat`), pastikan file `.meta` pasangannya sudah dibuat oleh Unity Editor sebelum di-commit dan di-push.
  - Jangan menghapus file lain dari index (`git rm -r --cached`) tanpa instruksi eksplisit dari user.
  - Pertahankan `.gitattributes` (`* text=auto`) kecuali ada kebutuhan spesifik (misal Git LFS untuk aset besar).

### Konvensi Pesan Commit (Conventional Commits)
Gunakan format:
```text
<type>(<scope>): <ringkasan singkat dalam bentuk imperatif>
```
- **Tipe:**
  - `feat`: fitur gameplay/UI/audio baru
  - `fix`: perbaikan bug atau error Unity
  - `refactor`: perapian struktur kode tanpa mengubah perilaku
  - `docs`: perubahan dokumentasi (`project.md`, `AGENTS.md`, README)
  - `chore`: konfigurasi repo, `.gitignore`, Package Manager, ProjectSettings
  - `style`: format kode / penyesuaian aset visual tanpa ubah logika
  - `perf`: optimasi performa
  - `build`: konfigurasi build / rilis Windows Desktop (atau WebGL)
- **Scope yang disarankan:** `core`, `gameplay`, `traffic`, `car`, `spawner`, `ui`, `audio`, `save`, `scene`, `git`, `docs`.
- **Contoh:**
  - `feat(traffic): add click and keyboard toggle for lights`
  - `fix(car): keep safe queue gap behind stopped vehicle`
  - `chore(git): add Unity .gitignore and stop tracking cache`
  - `docs: add AGENTS.md with project rules and commit guide`
- **Aturan Commit Lainnya:**
  - **Commit terpisah (granular):** Lakukan 1 commit per perubahan file script/prefab/scene atau per penambahan fitur kecil yang terfokus — **jangan** menggabungkan banyak file berbeda dari beberapa modul ke dalam 1 commit besar (hindari pesan generik seperti `"First Commit"`, `"update"`, atau `"fix bug"`).
  - Saat menambah, memindah, atau menghapus file di dalam `Assets/`, **selalu sertakan file `.meta` pasangannya** dalam commit yang sama.
  - Jika menggunakan branch terpisah untuk fitur besar, gunakan `feat/<nama-fitur>` atau `fix/<nama-bug>`, lalu merge ke `main` setelah bebas error di Unity.

---

## 7. Checklist Verifikasi Sebelum Selesai / Commit

1. Tidak ada error kompilasi C# atau `Console Error` di Unity.
2. Seluruh file baru di `Assets/` memiliki pasangan `.meta` yang dihasilkan oleh Unity Editor.
3. Tidak ada perubahan pada `Library/`, `Logs/`, atau `UserSettings/` yang ikut di-commit.
4. Perubahan relevan telah diuji di Play Mode Unity (jika agent tidak memiliki akses menjalankan Unity Editor secara langsung, **nyatakan secara eksplisit** bahwa pengujian Play Mode memerlukan verifikasi manual).
5. Perubahan tetap selaras dengan checklist kriteria wajib UCP 3 (a–j).
