using UnityEngine;
using UnityEngine.SceneManagement; 

public class Jogar : MonoBehaviour
{
    public void Ir()
    {
              SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

       
}
}
