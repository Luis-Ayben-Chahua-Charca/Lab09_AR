using UnityEngine;
using UnityEngine.SceneManagement;

// Carga otra escena desde el On Click de un botón.
// Las escenas deben estar en File > Build Profiles > Scene List.
public class CambiarEscena : MonoBehaviour
{
    public void Cargar(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
    }
}
