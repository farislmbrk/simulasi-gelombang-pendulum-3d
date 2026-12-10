using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class KameraInteraktif : MonoBehaviour
{
    [Header("Kamera Orbit (Tantangan 2B)")]
    public Transform targetDefault;
    public float jarak = 12f;
    public float kecepatanPutar = 0.3f;
    public float kecepatanZoom = 0.02f;
    public float minJarak = 3f;
    public float maxJarak = 25f;

    [Header("Panel Info Dinamis (Tantangan 2A & 2D)")]
    public TextMeshProUGUI teksInfoBandul;
    public GerakPendulum manager;

    private float rotasiX = 90f;
    private float rotasiY = 15f;
    private Transform targetAktif;
    private GameObject bandulTerpilih;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        targetAktif = targetDefault;
    }

    void LateUpdate()
    {
        if (cam == null || !cam.enabled) return;

        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse == null) return;

        // Tantangan 2A: Klik kiri mouse untuk memilih bandul
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Vector2 posMouse = mouse.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(posMouse);

            // Gunakan SphereCast agar bola yang bergerak cepat mudah diklik
            if (Physics.SphereCast(ray, 0.5f, out RaycastHit hit, 100f))
            {
                if (hit.collider.gameObject.name.StartsWith("Bola_") ||
                    (targetDefault != null && hit.collider.transform.IsChildOf(targetDefault)))
                {
                    bandulTerpilih = hit.collider.gameObject;
                    targetAktif = bandulTerpilih.transform;
                }
            }
        }

        // Tekan tombol R untuk reset fokus kamera ke tengah rangka
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            bandulTerpilih = null;
            targetAktif = targetDefault;
        }

        // Tantangan 2B: Tahan klik kanan untuk putar orbit & Scroll untuk zoom
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            rotasiX += delta.x * kecepatanPutar;
            rotasiY -= delta.y * kecepatanPutar;
            rotasiY = Mathf.Clamp(rotasiY, -20f, 85f);
        }

        float scrollY = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scrollY) > 0.01f)
        {
            jarak -= scrollY * kecepatanZoom;
            jarak = Mathf.Clamp(jarak, minJarak, maxJarak);
        }

        if (targetAktif != null)
        {
            Quaternion rotasi = Quaternion.Euler(rotasiY, rotasiX, 0);
            Vector3 posisiTujuan = targetAktif.position - (rotasi * Vector3.forward * jarak);
            transform.position = Vector3.Lerp(transform.position, posisiTujuan, Time.deltaTime * 10f);
            transform.LookAt(targetAktif.position);
        }

        UpdatePanelInfo();
    }

    void UpdatePanelInfo()
    {
        if (teksInfoBandul == null) return;

        if (bandulTerpilih != null)
        {
            Vector3 pos = bandulTerpilih.transform.position;
            teksInfoBandul.text = $"<b>Objek Terpilih:</b> {bandulTerpilih.name}\n" +
                                  $"<b>Posisi X:</b> {pos.x:F2} m\n" +
                                  $"<b>Ketinggian Y:</b> {pos.y:F2} m\n" +
                                  $"<i>(Tekan 'R' untuk reset fokus)</i>";
        }
        else
        {
            teksInfoBandul.text = "Klik bola untuk melihat info & fokus kamera";
        }
    }
}
