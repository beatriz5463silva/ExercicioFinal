using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoInformacao : MonoBehaviour
{
    public void Abririnfos()
    {
        SceneManager.LoadScene("infos");
    }
}
