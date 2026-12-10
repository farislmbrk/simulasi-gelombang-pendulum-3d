using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PolesVisualDanUI : MonoBehaviour
{
    private GerakPendulum manager;
    private HUDController hud;
    private PresetSkenario preset;
    private KameraInteraktif camInteraktif;
    private Camera camDepan;
    private Camera camAtas;

    private TextMeshProUGUI lblGrav, lblAmp, lblJml, lblWkt;
    private TextMeshProUGUI txtSiklus;
    private RectTransform fillSiklus;
    private GameObject panelRumus;
    private Button btnSinematik, btnSuara;
    private TextMeshProUGUI txtSinematik, txtSuara;

    private bool modeSinematik = false;
    private float sudutSinematik = 0f;
    private float waktuSiklus = 0f;
    private int jumlahBandulTerakhir = -1;
    private List<GameObject> objekRangka = new List<GameObject>();

    void Start()
    {
        manager = GetComponent<GerakPendulum>();
        if (manager == null) manager = FindFirstObjectByType<GerakPendulum>();
        hud = FindFirstObjectByType<HUDController>();
        preset = GetComponent<PresetSkenario>();
        if (preset == null) preset = FindFirstObjectByType<PresetSkenario>();
        camInteraktif = FindFirstObjectByType<KameraInteraktif>();

        GameObject goDepan = GameObject.Find("KameraDepan");
        if (goDepan != null) camDepan = goDepan.GetComponent<Camera>();
        if (camDepan == null) camDepan = Camera.main;

        GameObject goAtas = GameObject.Find("KameraAtas");
        if (goAtas != null) camAtas = goAtas.GetComponent<Camera>();

        AturTemaGelap();
        BangunRangka3D();
        if (manager != null) jumlahBandulTerakhir = manager.jumlahBola;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;
            }
            RapikanSeluruhUI(canvas.transform);
        }
    }

    void AturTemaGelap()
    {
        Color warnaBg = new Color(0.05f, 0.08f, 0.14f, 1f);
        if (camDepan != null)
        {
            camDepan.clearFlags = CameraClearFlags.SolidColor;
            camDepan.backgroundColor = warnaBg;
        }
        if (camAtas != null)
        {
            camAtas.clearFlags = CameraClearFlags.SolidColor;
            camAtas.backgroundColor = warnaBg;
        }
        RenderSettings.fog = true;
        RenderSettings.fogColor = warnaBg;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.015f;
    }

    void BangunRangka3D()
    {
        foreach (var go in objekRangka)
        {
            if (go != null) Destroy(go);
        }
        objekRangka.Clear();

        if (manager == null) return;
        float panjangZ = (manager.jumlahBola * manager.jarakBola) + 1.2f;
        Vector3 pusat = manager.transform.position;

        Material matRangka = new Material(Shader.Find("Standard"));
        matRangka.color = new Color(0.18f, 0.22f, 0.28f, 1f);
        matRangka.SetFloat("_Metallic", 0.7f);
        matRangka.SetFloat("_Glossiness", 0.6f);

        GameObject palang = GameObject.CreatePrimitive(PrimitiveType.Cube);
        palang.name = "RangkaPalangAtas";
        palang.transform.position = pusat + new Vector3(0, 0.15f, 0);
        palang.transform.localScale = new Vector3(0.35f, 0.25f, panjangZ);
        palang.GetComponent<Renderer>().material = matRangka;
        Destroy(palang.GetComponent<Collider>());
        objekRangka.Add(palang);

        float tinggiTiang = pusat.y + 2.15f;
        float posYTiang = (pusat.y - 2f) / 2f + 0.1f;

        for (int s = -1; s <= 1; s += 2)
        {
            GameObject tiang = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tiang.name = "TiangPenyangga";
            tiang.transform.position = new Vector3(0, posYTiang, s * (panjangZ / 2f - 0.15f));
            tiang.transform.localScale = new Vector3(0.35f, tinggiTiang, 0.35f);
            tiang.GetComponent<Renderer>().material = matRangka;
            Destroy(tiang.GetComponent<Collider>());
            objekRangka.Add(tiang);
        }
    }

    void RapikanSeluruhUI(Transform root)
    {
        Color bgPanel = new Color(0.06f, 0.10f, 0.18f, 0.85f);
        Color garisNeon = new Color(0.15f, 0.75f, 0.95f, 0.65f);
        Color btnNormal = new Color(0.10f, 0.20f, 0.34f, 0.95f);
        Color btnAksen = new Color(0.08f, 0.45f, 0.68f, 0.95f);
        Color btnMerah = new Color(0.55f, 0.16f, 0.22f, 0.95f);

        // 1. SIDEBAR KIRI
        GameObject sidebar = BuatPanelKaca(root, "SidebarKiri", new Vector2(-730, 0), new Vector2(400, 1020), bgPanel, garisNeon);
        sidebar.transform.SetAsFirstSibling();

        BuatLabelJudul(sidebar.transform, "PARAMETER FISIKA", new Vector2(0, 470), new Vector2(360, 30));

        Slider sGrav = CariSlider(root, "SliderGravitasi", 0);
        Slider sAmp = CariSlider(root, "SliderAmplitudo", 1);
        Slider sJml = CariSlider(root, "SliderJumlah", 2);
        Slider sWkt = CariSlider(root, "SliderWaktu", 3);

        lblGrav = AturSliderModern(sidebar.transform, sGrav, "Gravitasi: 9.81 m/s²", 415);
        lblAmp  = AturSliderModern(sidebar.transform, sAmp,  "Lebar Ayunan: 30 deg", 335);
        lblJml  = AturSliderModern(sidebar.transform, sJml,  "Jumlah Bola: 12", 255);
        lblWkt  = AturSliderModern(sidebar.transform, sWkt,  "Kecepatan Waktu: 1.0x", 175);

        // 2. KONTROL SIMULASI (GRID 2 KOLOM)
        BuatLabelJudul(sidebar.transform, "KONTROL SIMULASI", new Vector2(0, 110), new Vector2(360, 28));

        Button bCam = CariTombol(root, new string[] { "BtnKamera", "Ganti Kamera" });
        Button bJed = CariTombol(root, new string[] { "BtnJeda", "Jeda" });
        Button bGar = CariTombol(root, new string[] { "BtnGaris", "Garis" });
        Button bMenu = CariTombol(root, new string[] { "BtnMenu", "Menu Utama" });

        GayaTombol(sidebar.transform, bCam, "Ganti Kamera", new Vector2(-92, 65), new Vector2(172, 42), btnNormal);
        GayaTombol(sidebar.transform, bJed, "Jeda / Play", new Vector2(92, 65), new Vector2(172, 42), btnNormal);
        GayaTombol(sidebar.transform, bGar, "Garis On/Off", new Vector2(-92, 12), new Vector2(172, 42), btnNormal);

        btnSinematik = BuatTombolBaru(sidebar.transform, "Sinematik: OFF", new Vector2(92, 12), new Vector2(172, 42), btnNormal);
        txtSinematik = btnSinematik.GetComponentInChildren<TextMeshProUGUI>();
        btnSinematik.onClick.AddListener(ToggleSinematik);

        // 3. POLA & AUDIO
        BuatLabelJudul(sidebar.transform, "POLA GELOMBANG & AUDIO", new Vector2(0, -45), new Vector2(360, 28));

        Button bHeliks = BuatTombolBaru(sidebar.transform, "Pola Heliks", new Vector2(-92, -90), new Vector2(172, 42), btnAksen);
        bHeliks.onClick.AddListener(() => { if (hud != null) hud.PolaHeliks(); });

        Button bGanda = BuatTombolBaru(sidebar.transform, "Pola Ganda", new Vector2(92, -90), new Vector2(172, 42), btnAksen);
        bGanda.onClick.AddListener(() => { if (hud != null) hud.PolaGelombangGanda(); });

        btnSuara = BuatTombolBaru(sidebar.transform, "Suara Musik: ON", new Vector2(0, -142), new Vector2(356, 42), btnNormal);
        txtSuara = btnSuara.GetComponentInChildren<TextMeshProUGUI>();
        btnSuara.onClick.AddListener(ToggleSuaraLokal);

        // 4. SKENARIO GRAVITASI (GRID 3 KOLOM)
        BuatLabelJudul(sidebar.transform, "SKENARIO GRAVITASI PLANET", new Vector2(0, -200), new Vector2(360, 28));

        Button bBumi = CariTombol(root, new string[] { "Bumi" });
        Button bBulan = CariTombol(root, new string[] { "Bulan" });
        Button bJup = CariTombol(root, new string[] { "Jupiter" });

        GayaTombol(sidebar.transform, bBumi, "Bumi", new Vector2(-122, -245), new Vector2(110, 42), btnNormal);
        GayaTombol(sidebar.transform, bBulan, "Bulan", new Vector2(0, -245), new Vector2(110, 42), btnNormal);
        GayaTombol(sidebar.transform, bJup, "Jupiter", new Vector2(122, -245), new Vector2(110, 42), btnNormal);

        // 5. TOMBOL MENU UTAMA DI BAWAH SIDEBAR
        GayaTombol(sidebar.transform, bMenu, "Kembali ke Menu Utama", new Vector2(0, -450), new Vector2(356, 46), btnMerah);

        // 6. INDIKATOR SIKLUS ATAS TENGAH
        GameObject boxSiklus = BuatPanelKaca(root, "PanelSiklus", new Vector2(0, 495), new Vector2(460, 52), bgPanel, garisNeon);
        txtSiklus = BuatTeks(boxSiklus.transform, "Siklus Sinkronisasi Gelombang: 60.0 detik lagi", new Vector2(0, 8), new Vector2(440, 24), 15, TextAlignmentOptions.Center, Color.white);

        GameObject barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
        barBg.transform.SetParent(boxSiklus.transform, false);
        barBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -12);
        barBg.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 8);
        barBg.GetComponent<Image>().color = new Color(0.15f, 0.22f, 0.32f, 1f);

        GameObject barFill = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
        barFill.transform.SetParent(barBg.transform, false);
        fillSiklus = barFill.GetComponent<RectTransform>();
        fillSiklus.anchorMin = new Vector2(0, 0);
        fillSiklus.anchorMax = new Vector2(0, 1);
        fillSiklus.pivot = new Vector2(0, 0.5f);
        fillSiklus.anchoredPosition = Vector2.zero;
        fillSiklus.sizeDelta = new Vector2(420, 0);
        barFill.GetComponent<Image>().color = new Color(0.2f, 0.85f, 1f, 1f);

        // 7. PANEL KANAN ATAS: INFO OBJEK TERPILIH (BERSIH & RAPI)
        GameObject panelInfo = BuatPanelKaca(root, "PanelInfoObjek", new Vector2(730, 430), new Vector2(400, 160), bgPanel, garisNeon);
        BuatLabelJudul(panelInfo.transform, "INFO OBJEK TERPILIH", new Vector2(0, 55), new Vector2(360, 28));

        TextMeshProUGUI teksInfo = null;
        foreach (var t in root.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (t.gameObject.name.ToLower().Contains("teksinfo"))
            {
                teksInfo = t;
                break;
            }
        }
        if (teksInfo == null)
        {
            teksInfo = BuatTeks(panelInfo.transform, "Klik kiri pada bola untuk melihat detail & fokus kamera.", new Vector2(0, -12), new Vector2(360, 95), 16, TextAlignmentOptions.TopLeft, Color.white);
        }
        else
        {
            teksInfo.transform.SetParent(panelInfo.transform, false);
            RectTransform rtInfo = teksInfo.GetComponent<RectTransform>();
            rtInfo.anchorMin = new Vector2(0.5f, 0.5f);
            rtInfo.anchorMax = new Vector2(0.5f, 0.5f);
            rtInfo.pivot = new Vector2(0.5f, 0.5f);
            rtInfo.anchoredPosition = new Vector2(0, -14);
            rtInfo.sizeDelta = new Vector2(360, 95);
            teksInfo.fontSize = 16;
            teksInfo.alignment = TextAlignmentOptions.TopLeft;
            teksInfo.color = Color.white;
            teksInfo.text = "Klik kiri pada bola untuk melihat detail & fokus kamera.";
        }

        // 8. TOMBOL & KARTU EDUKASI RUMUS FISIKA (TEPAT DI BAWAH PANEL INFO)
        Button btnRumus = BuatTombolBaru(root, "? Info Rumus Fisika", new Vector2(730, 315), new Vector2(400, 40), btnAksen);
        panelRumus = BuatPanelKaca(root, "KartuRumusFisika", new Vector2(730, 185), new Vector2(400, 195), bgPanel, garisNeon);

        string nl = System.Environment.NewLine;
        string isiRumus = "<color=#38BDF8><b>RUMUS PERIODE BANDUL</b></color>" + nl +
                          "T = 2 * pi * sqrt(L / g)" + nl + nl +
                          "<color=#38BDF8><b>Perbandingan Gravitasi:</b></color>" + nl +
                          "- Bumi: 9.81 m/s² (Normal)" + nl +
                          "- Bulan: 1.62 m/s² (Ayunan Lambat)" + nl +
                          "- Jupiter: 24.79 m/s² (Ayunan Cepat)";

        BuatTeks(panelRumus.transform, isiRumus, new Vector2(0, 0), new Vector2(365, 175), 15, TextAlignmentOptions.TopLeft, new Color(0.92f, 0.96f, 1f, 1f));
        panelRumus.SetActive(false); // Tertutup rapi secara default agar layar lega, klik tombol untuk buka

        btnRumus.onClick.AddListener(() => {
            if (panelRumus != null) panelRumus.SetActive(!panelRumus.activeSelf);
        });

        // 9. BAR PETUNJUK KONTROL BAWAH
        GameObject barBawah = BuatPanelKaca(root, "BarPetunjuk", new Vector2(0, -505), new Vector2(920, 38), bgPanel, garisNeon);
        BuatTeks(barBawah.transform, "Klik Kiri Bola: Fokus & Info  |  Klik Kanan + Geser: Putar Kamera  |  Scroll: Zoom  |  R: Reset Kamera",
            new Vector2(0, 0), new Vector2(900, 30), 15, TextAlignmentOptions.Center, new Color(0.85f, 0.93f, 1f, 1f));
    }

    void Update()
    {
        if (manager == null) return;

        if (manager.jumlahBola != jumlahBandulTerakhir)
        {
            jumlahBandulTerakhir = manager.jumlahBola;
            BangunRangka3D();
        }

        if (lblGrav != null) lblGrav.text = $"Gravitasi: {manager.gravitasi:F2} m/s²";
        if (lblAmp != null)  lblAmp.text  = $"Lebar Ayunan: {manager.lebarAyunan:F0} deg";
        if (lblJml != null)  lblJml.text  = $"Jumlah Bola: {manager.jumlahBola}";
        if (lblWkt != null)  lblWkt.text  = $"Kecepatan Waktu: {Time.timeScale:F1}x";

        waktuSiklus = (waktuSiklus + Time.deltaTime) % 60f;
        float sisa = 60f - waktuSiklus;
        if (txtSiklus != null) txtSiklus.text = $"Siklus Sinkronisasi Gelombang: {sisa:F1} detik lagi";
        if (fillSiklus != null) fillSiklus.sizeDelta = new Vector2(420f * (waktuSiklus / 60f), 0);

        if (modeSinematik && camDepan != null && camDepan.enabled)
        {
            sudutSinematik += Time.unscaledDeltaTime * 18f;
            float rad = sudutSinematik * Mathf.Deg2Rad;
            Vector3 pusat = manager.transform.position + new Vector3(0, -1.2f, 0);
            float radius = 10.5f;
            Vector3 posBaru = pusat + new Vector3(Mathf.Cos(rad) * radius, 2.2f, Mathf.Sin(rad) * radius);
            camDepan.transform.position = Vector3.Lerp(camDepan.transform.position, posBaru, Time.unscaledDeltaTime * 5f);
            camDepan.transform.LookAt(pusat);
        }
    }

    void ToggleSinematik()
    {
        modeSinematik = !modeSinematik;
        if (camDepan != null && !camDepan.enabled)
        {
            camDepan.enabled = true;
            if (camAtas != null) camAtas.enabled = false;
        }
        if (camInteraktif != null)
        {
            camInteraktif.enabled = !modeSinematik;
        }
        if (txtSinematik != null)
        {
            txtSinematik.text = modeSinematik ? "Sinematik: ON" : "Sinematik: OFF";
        }
    }

    void ToggleSuaraLokal()
    {
        if (hud != null) hud.ToggleSuara();
        if (manager != null && txtSuara != null)
        {
            txtSuara.text = manager.nyalakanSuara ? "Suara Musik: ON" : "Suara Musik: OFF";
        }
    }

    // --- HELPER PENCARI & PEMBUAT UI ---
    Slider CariSlider(Transform root, string nama, int indeksCadangan)
    {
        Slider[] semua = root.GetComponentsInChildren<Slider>(true);
        foreach (var s in semua)
        {
            if (s.gameObject.name.ToLower().Contains(nama.ToLower())) return s;
        }
        if (indeksCadangan < semua.Length) return semua[indeksCadangan];
        return null;
    }

    Button CariTombol(Transform root, string[] kataKunci)
    {
        Button[] semua = root.GetComponentsInChildren<Button>(true);
        foreach (var b in semua)
        {
            string namaObj = b.gameObject.name.ToLower();
            TextMeshProUGUI tmp = b.GetComponentInChildren<TextMeshProUGUI>(true);
            string teksBtn = tmp != null ? tmp.text.ToLower() : "";
            foreach (string k in kataKunci)
            {
                string kl = k.ToLower();
                if (namaObj.Contains(kl) || teksBtn.Contains(kl)) return b;
            }
        }
        return null;
    }

    TextMeshProUGUI AturSliderModern(Transform parent, Slider s, string teksAwal, float posY)
    {
        TextMeshProUGUI lbl = BuatTeks(parent, teksAwal, new Vector2(0, posY + 24), new Vector2(350, 24), 16, TextAlignmentOptions.Left, Color.white);
        if (s != null)
        {
            s.transform.SetParent(parent, false);
            RectTransform rt = s.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, posY);
            rt.sizeDelta = new Vector2(350, 22);

            if (s.fillRect != null)
            {
                Image imgFill = s.fillRect.GetComponent<Image>();
                if (imgFill != null) imgFill.color = new Color(0.18f, 0.80f, 1f, 1f);
            }
        }
        return lbl;
    }

    void GayaTombol(Transform parent, Button b, string teks, Vector2 pos, Vector2 ukuran, Color warna)
    {
        if (b == null) return;
        b.transform.SetParent(parent, false);
        RectTransform rt = b.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;

        Image img = b.GetComponent<Image>();
        if (img != null) img.color = warna;

        TextMeshProUGUI tmp = b.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null)
        {
            tmp.text = teks;
            tmp.color = Color.white;
            tmp.fontSize = 15;
            tmp.fontStyle = FontStyles.Bold;
        }
    }

    Button BuatTombolBaru(Transform parent, string teks, Vector2 pos, Vector2 ukuran, Color warna)
    {
        GameObject go = new GameObject("Btn_" + teks, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        go.GetComponent<Image>().color = warna;

        BuatTeks(go.transform, teks, Vector2.zero, ukuran, 15, TextAlignmentOptions.Center, Color.white).fontStyle = FontStyles.Bold;
        return go.GetComponent<Button>();
    }

    GameObject BuatPanelKaca(Transform parent, string nama, Vector2 pos, Vector2 ukuran, Color bg, Color border)
    {
        GameObject go = new GameObject(nama, typeof(RectTransform), typeof(Image), typeof(Outline));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        go.GetComponent<Image>().color = bg;
        Outline outl = go.GetComponent<Outline>();
        outl.effectColor = border;
        outl.effectDistance = new Vector2(1.5f, -1.5f);
        return go;
    }

    void BuatLabelJudul(Transform parent, string teks, Vector2 pos, Vector2 ukuran)
    {
        TextMeshProUGUI t = BuatTeks(parent, teks, pos, ukuran, 13, TextAlignmentOptions.Left, new Color(0.25f, 0.85f, 1f, 1f));
        t.fontStyle = FontStyles.Bold;
    }

    TextMeshProUGUI BuatTeks(Transform parent, string isi, Vector2 pos, Vector2 ukuran, float fontSize, TextAlignmentOptions align, Color warna)
    {
        GameObject go = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.text = isi;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = warna;
        return t;
    }
}
