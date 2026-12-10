using UnityEngine;

public class PresetSkenario : MonoBehaviour
{
    public GerakPendulum manager;

    public void PilihSkenario(int indeks)
    {
        if (manager == null) return;

        switch (indeks)
        {
            case 0: // Bumi
                manager.gravitasi = 9.81f;
                manager.lebarAyunan = 30f;
                break;
            case 1: // Bulan
                manager.gravitasi = 1.62f;
                manager.lebarAyunan = 45f;
                break;
            case 2: // Jupiter
                manager.gravitasi = 24.79f;
                manager.lebarAyunan = 25f;
                break;
        }
        manager.ResetSimulasi();
        SimpanPengaturan();
    }

    public void SimpanPengaturan()
    {
        if (manager == null) return;
        PlayerPrefs.SetFloat("SimpanGravitasi", manager.gravitasi);
        PlayerPrefs.SetFloat("SimpanAmplitudo", manager.lebarAyunan);
        PlayerPrefs.Save();
    }

    void Start()
    {
        if (manager != null && PlayerPrefs.HasKey("SimpanGravitasi"))
        {
            manager.gravitasi = PlayerPrefs.GetFloat("SimpanGravitasi");
            manager.lebarAyunan = PlayerPrefs.GetFloat("SimpanAmplitudo");
        }
    }
}
