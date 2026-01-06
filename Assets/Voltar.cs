using UnityEngine;
using UnityEngine.SceneManagement;

public class Voltar : MonoBehaviour
{
    public void VoltarCena()
    {
        SceneManager.LoadScene("entrar"); // troca pelo nome correto da tua cena
    }
}
