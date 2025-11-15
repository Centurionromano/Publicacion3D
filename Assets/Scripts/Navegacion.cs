using UnityEngine;
using UnityEngine.SceneManagement;

public class Navegacion : MonoBehaviour
{
   
    

    public void IrASampleScene(string SampleScene)
    {
        SceneManager.LoadScene(SampleScene);
    }

    public void IrASampleScene1(string SampleScene1)
    {
        SceneManager.LoadScene(SampleScene1);
    }

}
