using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class PolesMainMenu : MonoBehaviour
{
    private List<Transform> bolaLatar = new List<Transform>();
    private List<Vector3> pivotLatar = new List<Vector3>();

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.12f, 1f);
            cam.transform.position = new Vector3(-7f, 1.5f, 0f);
            cam.transform.rotation = Quaternion.Euler(8f, 90f, 0f);
        }

        BangunPendulumLatar();
        BangunUIMenu();
    }

    void BangunPendulumLatar()
    {
        int jumlah = 14;
        float jarak = 0.55f;
        float awalZ = -((jumlah - 1) * jarak) / 2f;

        GameObject induk = new GameObject("LatarPendulumMenu");
        induk.transform.position = new Vector3(0f, 3.8f, 0f);

        for (int i = 0; i < jumlah; i++)
        {
            Vector3 pivot = induk.transform.position + new Vector3(0f, 0f, awalZ + i * jarak);
            GameObject bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bola.transform.SetParent(induk.transform);
            bola.transform.localScale = Vector3.one * 0.35f;
            Destroy(bola.GetComponent<Collider>());

            Renderer rend = bola.GetComponent<Renderer>();
            if (rend != null)
            {
                Color warna = Color.HSVToRGB((float)i / jumlah, 0.8f, 1f);
                rend.material.color = warna;
                rend.material.EnableKeyword("_EMISSION");
                rend.material.SetColor("_EmissionColor", warna * 1.5f);
            }

            bolaLatar.Add(bola.transform);
            pivotLatar.Add(pivot);
        }
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < bolaLatar.Count; i++)
        {
            float periode = 45f / (15 + i);
            float panjang = 9.81f * Mathf.Pow(periode / (2f * Mathf.PI), 2f);
            float omega = (2f * Mathf.PI) / periode;
            float sudut = 25f * Mathf.Deg2Rad * Mathf.Cos(omega * t);

            float x = panjang * Mathf.Sin(sudut);
            float y = -panjang * Mathf.Cos(sudut);
            bolaLatar[i].position = pivotLatar[i] + new Vector3(x, y, 0f);
        }
    }

    void BangunUIMenu()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject cObj = new GameObject("CanvasMenu");
            canvas = cObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = cObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            cObj.AddComponent<GraphicRaycaster>();
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // Bersihkan elemen teks/tombol bawaan jika ada agar tidak bertumpuk
        foreach (Transform child in canvas.transform)
        {
            child.gameObject.SetActive(false);
        }

        // Kartu Kaca Utama
        GameObject kartu = new GameObject("KartuMenu");
        kartu.transform.SetParent(canvas.transform, false);
        RectTransform rtKartu = kartu.AddComponent<RectTransform>();
        rtKartu.anchorMin = new Vector2(0.5f, 0.5f);
        rtKartu.anchorMax = new Vector2(0.5f, 0.5f);
        rtKartu.sizeDelta = new Vector2(820f, 440f);
        Image imgKartu = kartu.AddComponent<Image>();
        imgKartu.color = new Color(0.05f, 0.08f, 0.16f, 0.85f);
        Outline garis = kartu.AddComponent<Outline>();
        garis.effectColor = new Color(0.22f, 0.74f, 0.97f, 0.65f);
        garis.effectDistance = new Vector2(2f, -2f);

        // Label Mata Kuliah
        BuatTeks(kartu.transform, "PROYEK AKHIR GRAFIKA KOMPUTER", new Vector2(0f, 145f), new Vector2(740f, 35f), 18, new Color(0.22f, 0.74f, 0.97f, 1f), FontStyles.Bold);

        // Judul Utama
        BuatTeks(kartu.transform, "SIMULASI GELOMBANG\nPENDULUM 3D", new Vector2(0f, 55f), new Vector2(760f, 120f), 44, Color.white, FontStyles.Bold);

        // Subjudul
        BuatTeks(kartu.transform, "Eksplorasi Gerak Harmonik Sederhana, Resonansi Fase & Visualisasi Gelombang", new Vector2(0f, -35f), new Vector2(720f, 45f), 20, new Color(0.8f, 0.85f, 0.92f, 1f), FontStyles.Normal);

        // Tombol Mulai
        GameObject btnObj = new GameObject("BtnMulaiSimulasi");
        btnObj.transform.SetParent(kartu.transform, false);
        RectTransform rtBtn = btnObj.AddComponent<RectTransform>();
        rtBtn.anchoredPosition = new Vector2(0f, -125f);
        rtBtn.sizeDelta = new Vector2(320f, 64f);
        Image imgBtn = btnObj.AddComponent<Image>();
        imgBtn.color = new Color(0.02f, 0.55f, 0.82f, 1f);
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => SceneManager.LoadScene("SimulasiPendulum"));

        BuatTeks(btnObj.transform, "MULAI SIMULASI", Vector2.zero, new Vector2(300f, 55f), 24, Color.white, FontStyles.Bold);
    }

    void BuatTeks(Transform parent, string isi, Vector2 pos, Vector2 ukuran, float fontSize, Color warna, FontStyles gaya)
    {
        GameObject obj = new GameObject("TeksMenu");
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = isi;
        tmp.fontSize = fontSize;
        tmp.color = warna;
        tmp.fontStyle = gaya;
        tmp.alignment = TextAlignmentOptions.Center;
    }
}
