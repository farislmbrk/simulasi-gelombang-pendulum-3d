<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/87d2048b-b560-429b-bb56-a29e27790188" /># Simulasi Gelombang Pendulum 3D (*Pendulum Wave*)

Simulasi interaktif 3D berbasis fisika harmonik sederhana yang memvisualisasikan fenomena **Gelombang Pendulum** menggunakan **Unity 6000.6.6f1 (Built-in Render Pipeline)**.

##  Tautan Proyek
* **Live Demo (WebGL / itch.io):** [Klik di sini untuk mencoba simulasi]((https://farislmbrk.itch.io/simulasi-gelombang-pendulum-3d))
* **Video Demo (YouTube / Google Drive):** [Klik di sini untuk menonton video demo](ISI_LINK_VIDEO_DEMO)

##  Anggota Kelompok & Pembagian Peran
1. **Faris (`@farislmbrk`)** – *Lead Developer & Fisika Simulasi* (`GerakPendulum.cs`, integrasi sistem, *build* WebGL)
2. **Hana Mizu** – *Kamera & Interaksi* (`KameraInteraktif.cs`, `PresetSkenario.cs`, uji coba skenario)
3. **Ariani** – *UI/UX, Pencahayaan & Aset* (`HUDController.cs`, `PolesVisualDanUI.cs`, *3-point lighting*, material & *normal map*)

##  Fitur & Kontrol Simulasi
* **Pengaturan Parameter Real-Time:** Mengubah nilai percepatan gravitasi ($g$), lebar ayunan (amplitudo), jumlah bola (3–25 bandul), dan kecepatan waktu simulasi.
* **Preset Skenario Planet:** Perbandingan langsung gravitasi **Bumi** ($9,81\text{ m/s}^2$), **Bulan** ($1,62\text{ m/s}^2$), dan **Jupiter** ($24,79\text{ m/s}^2$).
* **Kontrol Kamera Interaktif:**
  * **Tahan Klik Kanan + Geser Mouse:** Memutar sudut pandang kamera orbit.
  * **Scroll Mouse:** Memperbesar / memperkecil (*Zoom*).
  * **Klik Kiri pada Bola:** Fokus mengikuti pergerakan bola dan menampilkan koordinat *real-time*.
  * **Tombol `R`:** Mengembalikan posisi kamera ke tengah.
  * **Tombol UI:** Ganti Kamera (Depan/Atas), Mode Sinematik, Jeda/Lanjut, Garis On/Off, Lompat Pola (Heliks & Gelombang Ganda), serta Audio Harmonik On/Off.

##  Teknologi & Alat Bantu
* **Engine:** Unity 6000.6.6f1 (Built-in Render Pipeline)
* **Bahasa Pemrograman:** C#
* **Alat Bantu Pengembangan:** Asisten AI (digunakan sebagai alat bantu penyusunan struktur skrip dan *debugging*, dengan seluruh logika telah ditinjau dan diuji oleh tim).
