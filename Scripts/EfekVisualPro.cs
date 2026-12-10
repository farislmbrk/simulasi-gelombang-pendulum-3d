using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EfekVisualPro : MonoBehaviour
{
    private GerakPendulum manager;
    private LineRenderer garisGelombangWebGL;
    private List<LineRenderer> taliWebGL = new List<LineRenderer>();
    private List<Transform> daftarBola = new List<Transform>();
    private List<float> posisiZSebelumnya = new List<float>();

    // Grafik Osiloskop Real-Time (Tantangan 4D)
    private Texture2D teksturGrafik;
    private Color[] pikselKosong;
    private List<float> riwayatSimpangan = new List<float>();
    private int lebarGrafik = 280;
    private int tinggiGrafik = 110;

    void Start()
    {
        manager = GetComponent<GerakPendulum>();
        BuatLantaiGridFuturistik();
        BuatPartikelLatarHidup();
        SiapkanGarisGelombangWebGL();
        BuatGrafikOsiloskopUI();
    }

    // 1. Lantai Grid Futuristik (Sci-Fi Lab Floor)
    void BuatLantaiGridFuturistik()
    {
        GameObject lantai = GameObject.Find("Plane");
        if (lantai == null) return;

        int ukuran = 256;
        Texture2D texGrid = new Texture2D(ukuran, ukuran);
        Color warnaDasar = new Color(0.04f, 0.06f, 0.12f, 1f);
        Color warnaGaris = new Color(0.15f, 0.45f, 0.75f, 1f);

        for (int y = 0; y < ukuran; y++)
        {
            for (int x = 0; x < ukuran; x++)
            {
                bool garisTepi = (x < 4 || y < 4);
                texGrid.SetPixel(x, y, garisTepi ? warnaGaris : warnaDasar);
            }
        }
        texGrid.Apply();
        texGrid.wrapMode = TextureWrapMode.Repeat;

        Renderer rend = lantai.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.mainTexture = texGrid;
            rend.material.mainTextureScale = new Vector2(25, 25);
            rend.material.SetFloat("_Glossiness", 0.6f);
        }
    }

    // 2. Partikel Debu Cahaya Melayang (Tantangan 3E: Latar yang Hidup)
    void BuatPartikelLatarHidup()
    {
        GameObject objPartikel = new GameObject("PartikelLatarHidup");
        objPartikel.transform.position = new Vector3(0, 3, 0);

        ParticleSystem ps = objPartikel.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 8f;
        main.startSpeed = 0.25f;
        main.startSize = 0.06f;
        main.maxParticles = 150;
        main.startColor = new Color(0.4f, 0.85f, 1f, 0.45f);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(16f, 8f, 16f);

        var renderer = objPartikel.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
    }

    // 3. Tali & Garis Gelombang Permanen untuk Browser WebGL
    void SiapkanGarisGelombangWebGL()
    {
        GameObject objGaris = new GameObject("GarisGelombangWebGL");
        objGaris.transform.SetParent(transform);
        garisGelombangWebGL = objGaris.AddComponent<LineRenderer>();
        garisGelombangWebGL.material = new Material(Shader.Find("Sprites/Default"));
        garisGelombangWebGL.startWidth = 0.035f;
        garisGelombangWebGL.endWidth = 0.035f;
        garisGelombangWebGL.startColor = new Color(1f, 0.9f, 0.2f, 0.75f);
        garisGelombangWebGL.endColor = new Color(0.2f, 0.95f, 1f, 0.75f);
    }

    void SinkronisasiDaftarBola()
    {
        if (daftarBola.Count == transform.childCount - 1) return;

        daftarBola.Clear();
        posisiZSebelumnya.Clear();
        foreach (var t in taliWebGL)
        {
            if (t != null) Destroy(t.gameObject);
        }
        taliWebGL.Clear();

        foreach (Transform anak in transform)
        {
            if (anak.name.StartsWith("Bola_"))
            {
                daftarBola.Add(anak);
                posisiZSebelumnya.Add(anak.localPosition.x);

                GameObject objTali = new GameObject("Tali_" + anak.name);
                objTali.transform.SetParent(anak);
                LineRenderer lr = objTali.AddComponent<LineRenderer>();
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startWidth = 0.015f;
                lr.endWidth = 0.015f;
                lr.startColor = new Color(1f, 1f, 1f, 0.25f);
                lr.endColor = new Color(1f, 1f, 1f, 0.45f);
                lr.positionCount = 2;
                taliWebGL.Add(lr);
            }
        }
    }

    // 4. Grafik Osiloskop Sinus Real-Time di Pojok Kanan Bawah (Tantangan 4D)
    void BuatGrafikOsiloskopUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject panelGrafik = new GameObject("PanelGrafikSinus");
        panelGrafik.transform.SetParent(canvas.transform, false);

        RectTransform rect = panelGrafik.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-30, 50);
        rect.sizeDelta = new Vector2(lebarGrafik + 20, tinggiGrafik + 45);

        Image bg = panelGrafik.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.08f, 0.15f, 0.8f);

        // Judul Grafik
        GameObject objJudul = new GameObject("JudulGrafik");
        objJudul.transform.SetParent(panelGrafik.transform, false);
        TextMeshProUGUI teks = objJudul.AddComponent<TextMeshProUGUI>();
        teks.text = "Grafik Simpangan Real-Time (Bandul 1)";
        teks.fontSize = 14;
        teks.color = new Color(0.4f, 0.9f, 1f, 1f);
        teks.alignment = TextAlignmentOptions.Center;
        RectTransform rectTeks = teks.GetComponent<RectTransform>();
        rectTeks.anchorMin = new Vector2(0, 1);
        rectTeks.anchorMax = new Vector2(1, 1);
        rectTeks.pivot = new Vector2(0.5f, 1);
        rectTeks.anchoredPosition = new Vector2(0, -6);
        rectTeks.sizeDelta = new Vector2(0, 24);

        // Kanvas Piksel Grafik
        GameObject objImg = new GameObject("KanvasGelombang");
        objImg.transform.SetParent(panelGrafik.transform, false);
        RawImage rawImg = objImg.AddComponent<RawImage>();
        RectTransform rectImg = rawImg.GetComponent<RectTransform>();
        rectImg.anchoredPosition = new Vector2(0, -12);
        rectImg.sizeDelta = new Vector2(lebarGrafik, tinggiGrafik);

        teksturGrafik = new Texture2D(lebarGrafik, tinggiGrafik);
        pikselKosong = new Color[lebarGrafik * tinggiGrafik];
        for (int i = 0; i < pikselKosong.Length; i++)
        {
            pikselKosong[i] = new Color(0.02f, 0.04f, 0.08f, 1f);
        }
        rawImg.texture = teksturGrafik;
    }

    void LateUpdate()
    {
        SinkronisasiDaftarBola();
        if (daftarBola.Count == 0) return;

        bool garisAktif = (manager != null) ? manager.tampilkanGaris : true;
        garisGelombangWebGL.enabled = garisAktif;
        garisGelombangWebGL.positionCount = daftarBola.Count;

        for (int i = 0; i < daftarBola.Count; i++)
        {
            Transform bola = daftarBola[i];
            Vector3 posisiBola = bola.position;
            Vector3 titikAtas = new Vector3(transform.position.x, transform.position.y, posisiBola.z);

            // Update tali WebGL
            if (i < taliWebGL.Count && taliWebGL[i] != null)
            {
                taliWebGL[i].enabled = garisAktif;
                taliWebGL[i].SetPosition(0, titikAtas);
                taliWebGL[i].SetPosition(1, posisiBola);
            }

            // Update garis gelombang kuning-cyan antar-bola
            garisGelombangWebGL.SetPosition(i, posisiBola);

            // Efek Beat Pulse (bola membesar sesaat saat melewati tengah X = 0)
            float xSekarang = bola.localPosition.x;
            if ((posisiZSebelumnya[i] < 0 && xSekarang >= 0) || (posisiZSebelumnya[i] > 0 && xSekarang <= 0))
            {
                bola.localScale = Vector3.one * 0.56f;
            }
            else
            {
                bola.localScale = Vector3.Lerp(bola.localScale, Vector3.one * 0.4f, Time.deltaTime * 10f);
            }
            posisiZSebelumnya[i] = xSekarang;
        }

        UpdateGrafikOsiloskop();
    }

    void UpdateGrafikOsiloskop()
    {
        if (teksturGrafik == null || daftarBola.Count == 0) return;

        float simpangan = daftarBola[0].localPosition.x;
        riwayatSimpangan.Add(simpangan);
        if (riwayatSimpangan.Count > lebarGrafik)
        {
            riwayatSimpangan.RemoveAt(0);
        }

        teksturGrafik.SetPixels(pikselKosong);

        // Garis tengah sumbu X
        int tengahY = tinggiGrafik / 2;
        for (int x = 0; x < lebarGrafik; x++)
        {
            teksturGrafik.SetPixel(x, tengahY, new Color(1f, 1f, 1f, 0.15f));
        }

        // Gambar kurva gelombang sinus
        for (int x = 0; x < riwayatSimpangan.Count; x++)
        {
            int y = tengahY + Mathf.RoundToInt(riwayatSimpangan[x] * 14f);
            y = Mathf.Clamp(y, 2, tinggiGrafik - 3);
            teksturGrafik.SetPixel(x, y, Color.cyan);
            teksturGrafik.SetPixel(x, y + 1, Color.cyan);
            teksturGrafik.SetPixel(x, y - 1, new Color(0f, 0.7f, 1f, 0.5f));
        }

        teksturGrafik.Apply();
    }
}
