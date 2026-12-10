using System.Collections.Generic;
using UnityEngine;

public class GerakPendulum : MonoBehaviour
{
    [Header("Pengaturan Bola")]
    public GameObject cetakanBola;
    [Range(3, 25)] public int jumlahBola = 12;
    public float jarakBola = 0.6f;

    [Header("Parameter Fisika")]
    public float gravitasi = 9.81f;
    [Range(5f, 60f)] public float lebarAyunan = 30f;
    public float durasiSiklus = 60f;
    public int osilasiDasar = 20;

    [Header("Visual & Audio")]
    public bool tampilkanGaris = true;
    public bool nyalakanSuara = true;

    private List<Transform> daftarBola = new List<Transform>();
    private List<Vector3> titikGantung = new List<Vector3>();
    private List<AudioSource> sumberSuara = new List<AudioSource>();
    private List<float> sudutSebelumnya = new List<float>();
    private float waktu = 0f;

    private readonly float[] skalaPentatonik = { 261.63f, 293.66f, 329.63f, 392.00f, 440.00f };

    void Start()
    {
        BuatBola();
    }

    public void BuatBola()
    {
        foreach (var b in daftarBola)
        {
            if (b != null) Destroy(b.gameObject);
        }
        daftarBola.Clear();
        titikGantung.Clear();
        sumberSuara.Clear();
        sudutSebelumnya.Clear();

        if (cetakanBola == null) return;

        float posisiAwal = -((jumlahBola - 1) * jarakBola) / 2f;

        for (int i = 0; i < jumlahBola; i++)
        {
            Vector3 posisiGantung = transform.position + new Vector3(0, 0, posisiAwal + (i * jarakBola));
            GameObject bolaBaru = Instantiate(cetakanBola, posisiGantung, Quaternion.identity, transform);
            bolaBaru.name = "Bola_" + (i + 1);

            float rasio = jumlahBola > 1 ? (float)i / (jumlahBola - 1) : 0f;
            Color warnaGradasi = Color.HSVToRGB(Mathf.Lerp(0.55f, 0.05f, rasio), 0.9f, 1f);
            Renderer rend = bolaBaru.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = warnaGradasi;
                rend.material.EnableKeyword("_EMISSION");
                rend.material.SetColor("_EmissionColor", warnaGradasi * 1.5f);
            }

            TrailRenderer trail = bolaBaru.GetComponent<TrailRenderer>();
            if (trail != null)
            {
                trail.startColor = warnaGradasi;
                trail.endColor = new Color(warnaGradasi.r, warnaGradasi.g, warnaGradasi.b, 0f);
            }

            AudioSource audio = bolaBaru.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            audio.volume = 0.35f;
            int oktaf = i / skalaPentatonik.Length;
            float freq = skalaPentatonik[i % skalaPentatonik.Length] * Mathf.Pow(2f, oktaf * 0.5f);
            audio.clip = BuatNadaDenting(freq, 0.35f);

            daftarBola.Add(bolaBaru.transform);
            titikGantung.Add(posisiGantung);
            sumberSuara.Add(audio);
            sudutSebelumnya.Add(lebarAyunan * Mathf.Deg2Rad);
        }
    }

    private AudioClip BuatNadaDenting(float frekuensi, float durasi)
    {
        int sampleRate = 44100;
        int jumlahSample = Mathf.RoundToInt(sampleRate * durasi);
        AudioClip clip = AudioClip.Create("Nada_" + frekuensi, jumlahSample, 1, sampleRate, false);
        float[] data = new float[jumlahSample];

        for (int s = 0; s < jumlahSample; s++)
        {
            float t = (float)s / sampleRate;
            float env = Mathf.Exp(-t * 10f);
            float gelombang = Mathf.Sin(2f * Mathf.PI * frekuensi * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * frekuensi * t);
            data[s] = gelombang * env * 0.5f;
        }

        clip.SetData(data, 0);
        return clip;
    }

    void Update()
    {
        waktu += Time.deltaTime;
        float sudutMaks = lebarAyunan * Mathf.Deg2Rad;

        for (int i = 0; i < daftarBola.Count; i++)
        {
            if (daftarBola[i] == null) continue;

            float periode = durasiSiklus / (osilasiDasar + i);
            float panjangTali = gravitasi * Mathf.Pow(periode / (2f * Mathf.PI), 2f);

            float kecepatanSudut = (2f * Mathf.PI) / periode;
            float sudutSekarang = sudutMaks * Mathf.Cos(kecepatanSudut * waktu);

            if (nyalakanSuara && i < sumberSuara.Count && sumberSuara[i] != null)
            {
                if ((sudutSebelumnya[i] > 0f && sudutSekarang <= 0f) || (sudutSebelumnya[i] < 0f && sudutSekarang >= 0f))
                {
                    sumberSuara[i].PlayOneShot(sumberSuara[i].clip);
                }
            }
            sudutSebelumnya[i] = sudutSekarang;

            float x = panjangTali * Mathf.Sin(sudutSekarang);
            float y = -panjangTali * Mathf.Cos(sudutSekarang);

            Vector3 posisiBaru = titikGantung[i] + new Vector3(x, y, 0);
            daftarBola[i].position = posisiBaru;

            if (tampilkanGaris)
            {
                Debug.DrawLine(titikGantung[i], posisiBaru, Color.white);
                if (i > 0 && daftarBola[i - 1] != null)
                {
                    Debug.DrawLine(daftarBola[i - 1].position, posisiBaru, Color.yellow);
                }
            }
        }
    }

    public void ResetSimulasi()
    {
        waktu = 0f;
    }

    public void SetFaseWaktu(float fraksiSiklus)
    {
        waktu = durasiSiklus * fraksiSiklus;
    }

    void OnDrawGizmos()
    {
        if (!tampilkanGaris || daftarBola == null) return;
        for (int i = 0; i < daftarBola.Count; i++)
        {
            if (daftarBola[i] == null) continue;
            Gizmos.color = Color.white;
            Gizmos.DrawLine(titikGantung[i], daftarBola[i].position);
            if (i > 0 && daftarBola[i - 1] != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(daftarBola[i - 1].position, daftarBola[i].position);
            }
        }
    }
}
