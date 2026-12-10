using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public GerakPendulum manager;
    public Camera kameraUtama;
    public Camera kameraAtas;

    public Slider sliderGravitasi;
    public Slider sliderAmplitudo;
    public Slider sliderJumlahBola;
    public Slider sliderKecepatanWaktu;

    void Start()
    {
        if (kameraUtama != null) kameraUtama.enabled = true;
        if (kameraAtas != null) kameraAtas.enabled = false;

        if (sliderGravitasi != null)
            sliderGravitasi.onValueChanged.AddListener(v => { if (manager != null) manager.gravitasi = v; });

        if (sliderAmplitudo != null)
            sliderAmplitudo.onValueChanged.AddListener(v => { if (manager != null) manager.lebarAyunan = v; });

        if (sliderJumlahBola != null)
            sliderJumlahBola.onValueChanged.AddListener(v => {
                if (manager != null)
                {
                    manager.jumlahBola = Mathf.RoundToInt(v);
                    manager.BuatBola();
                }
            });

        if (sliderKecepatanWaktu != null)
            sliderKecepatanWaktu.onValueChanged.AddListener(v => Time.timeScale = v);
    }

    public void GantiKamera()
    {
        if (kameraUtama == null || kameraAtas == null) return;
        kameraUtama.enabled = !kameraUtama.enabled;
        kameraAtas.enabled = !kameraAtas.enabled;
    }

    public void ToggleJeda()
    {
        Time.timeScale = (Time.timeScale == 0f) ? 1f : 0f;
    }

    public void ToggleGaris()
    {
        if (manager != null) manager.tampilkanGaris = !manager.tampilkanGaris;
    }

    public void PolaHeliks()
    {
        if (manager != null) manager.SetFaseWaktu(0.25f);
    }

    public void PolaGelombangGanda()
    {
        if (manager != null) manager.SetFaseWaktu(0.5f);
    }

    public void ToggleSuara()
    {
        if (manager != null) manager.nyalakanSuara = !manager.nyalakanSuara;
    }

    public void KeMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
