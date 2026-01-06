using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using System.Globalization;

public class FazerJogo : MonoBehaviour
{
    [Header("Textos")]
    public TMP_Text TextoPergunta;
    public TMP_Text TextoResposta1;
    public TMP_Text TextoResposta2;
    public TMP_Text TextoResposta3;
    public TMP_Text TextoResposta4;
    public TMP_Text Pontos;

    [Header("Mensagem")]
    public TMP_Text TextoMensagem;

    [Header("Botões de Resposta")]
    public Button botao1;
    public Button botao2;
    public Button botao3;
    public Button botao4;

    [Header("Imagem de Fundo")]
    public RawImage fundo;
    public Texture[] imagensPerguntas;

    [Header("Sons")]
    public AudioSource audioMusica;   // 🎵 música de fundo
    public AudioSource audioEfeitos;  // 🔊 efeitos
    public AudioClip somFundo;
    public AudioClip somCerto;
    public AudioClip somErrado;

    private int pontos = 0;
    private int indicePerguntaAtual = 0;
    private bool esperandoMensagem = false;

    string[] perguntas = new string[]
    {
        "Os rins fazem parte de que Sistema do corpo humano?",
        "O intestino delgado faz parte de que Sistema do nosso corpo?",
        "O coração pertence a que Sistema do corpo humano?",
        "Os pulmões fazem parte de que Sistema do corpo humano?",
        "Os ossos pertencem a que Sistema do nosso corpo?",
        "Os músculos fazem parte de que sistema do corpo humano?",
        "Os nervos pertencem a que sistema do nosso corpo?",
        "O útero pertence a que Sistema do corpo humano?"
    };

    string[] respostasCertas = new string[]
    {
        "Sistema Urinário",
        "Sistema Digestivo",
        "Sistema Cardiovascular",
        "Sistema Respiratório",
        "Sistema Esquelético",
        "Sistema Muscular",
        "Sistema Nervoso",
        "Sistema Reprodutor"
    };

    string[,] respostasErradas = new string[,]
    {
        { "Sistema Reprodutor", "Sistema Digestivo", "Sistema Cardiovascular" },
        { "Sistema Muscular", "Sistema Urinário", "Sistema Nervoso" },
        { "Sistema Nervoso", "Sistema Respiratório", "Sistema Muscular" },
        { "Sistema Esquelético", "Sistema Muscular", "Sistema Reprodutor" },
        { "Sistema Cardiovascular", "Sistema Muscular", "Sistema Reprodutor" },
        { "Sistema Respiratório", "Sistema Reprodutor", "Sistema Digestivo" },
        { "Sistema Respiratório", "Sistema Cardiovascular", "Sistema Urinário" },
        { "Sistema Urinário", "Sistema Nervoso", "Sistema Esquelético" }
    };

    void Start()
    {
        pontos = 0;
        Pontos.text = "Pontos: " + pontos.ToString("N0", new CultureInfo("pt-PT"));
        indicePerguntaAtual = 0;
        TextoMensagem.gameObject.SetActive(false);

        // 🎵 Tocar música de fundo com volume baixo
        if (audioMusica != null && somFundo != null)
        {
            audioMusica.loop = true;
            audioMusica.volume = 0.25f; // volume base do AudioSource
            audioMusica.PlayOneShot(somFundo, 0.15f); // 🔉 volume final mais baixo
        }

        MostraPergunta();
    }

    void MostraPergunta()
    {
        EventSystem.current.SetSelectedGameObject(null);
        TextoMensagem.gameObject.SetActive(false);

        TextoPergunta.text = perguntas[indicePerguntaAtual];

        if (indicePerguntaAtual < imagensPerguntas.Length)
            fundo.texture = imagensPerguntas[indicePerguntaAtual];

        Button[] botoesRespostas = { botao1, botao2, botao3, botao4 };
        TMP_Text[] textos = { TextoResposta1, TextoResposta2, TextoResposta3, TextoResposta4 };

        foreach (Button b in botoesRespostas)
            b.onClick.RemoveAllListeners();

        int posicaoCerta = Random.Range(0, 4);
        int erradaIndex = 0;

        for (int i = 0; i < 4; i++)
        {
            if (i == posicaoCerta)
            {
                textos[i].text = respostasCertas[indicePerguntaAtual];
                botoesRespostas[i].onClick.AddListener(() => ClicarResposta(true));
            }
            else
            {
                textos[i].text = respostasErradas[indicePerguntaAtual, erradaIndex];
                botoesRespostas[i].onClick.AddListener(() => ClicarResposta(false));
                erradaIndex++;
            }
        }
    }

    void ClicarResposta(bool acertou)
    {
        if (!esperandoMensagem)
        {
            StartCoroutine(MostrarMensagem(acertou));
        }
    }

    IEnumerator MostrarMensagem(bool acertou)
    {
        esperandoMensagem = true;

        if (acertou)
        {
            pontos += 10;
            TextoMensagem.text = "Parabéns! <br> Conseguistes, vamos para a próxima pergunta!";
            audioEfeitos.PlayOneShot(somCerto); // ✅ som certo
        }
        else
        {
            pontos -= 5;
            TextoMensagem.text = "Ohh, erraste! <br> Não faz mal, tenta novamente.";
            audioEfeitos.PlayOneShot(somErrado); // ❌ som errado
        }

        Pontos.text = "Pontos: " + pontos.ToString("N0", new CultureInfo("pt-PT"));
        TextoMensagem.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        TextoMensagem.gameObject.SetActive(false);
        esperandoMensagem = false;

        if (acertou)
        {
            ProximaPergunta();
        }
    }

    void ProximaPergunta()
    {
        indicePerguntaAtual++;

        if (indicePerguntaAtual >= perguntas.Length)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
        else
        {
            MostraPergunta();
        }
    }
}
