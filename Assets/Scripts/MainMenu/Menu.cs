using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    public void EmpezarElJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    }


    public void RegresarAlMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Asegúrate de que el nombre coincida con el de tu escena
    }



    public void SalidDelJuego()

    {
        Application.Quit();
        Debug.Log("Salir del juego");

    }







}
