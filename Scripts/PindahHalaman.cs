using UnityEngine;
using UnityEngine.SceneManagement;

public class PindahHalaman : MonoBehaviour
{
    public void KeSimulasi()
    {
        SceneManager.LoadScene("SimulasiPendulum");
    }
}
