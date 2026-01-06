using UnityEngine;

public class Sair : MonoBehaviour
{
    public void SairDoJogo()
    {
        Debug.Log("Botão Sair clicado"); // Teste no Editor
        Application.Quit();               // Fecha o .exe
    }
}
