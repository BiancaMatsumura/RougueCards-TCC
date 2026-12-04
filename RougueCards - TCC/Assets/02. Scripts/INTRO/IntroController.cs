using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    [System.Serializable]
    private class Frase
    {
        [TextArea] public string texto;
        [Min(0f)] public float tempo = 2.5f; // segundos parada na tela
    }

    [Header("Frases (texto e tempo de cada uma)")]
    [SerializeField]
    private Frase[] falas =
    {
        new Frase { texto = "", tempo = 3.5f },
        new Frase { texto = "", tempo = 2.5f },
        new Frase { texto = "", tempo = 2.5f },
        new Frase { texto = "", tempo = 3f },
        new Frase { texto = "", tempo = 2.5f },
        new Frase { texto = "", tempo = 3.5f }
    };

    [Header("UI")]
    [SerializeField] private TMP_Text textoPrincipal;
    [SerializeField] private TMP_Text textoPular;

    [Header("Cena")]
    [SerializeField] private string proximaCena = "NomeDaSuaCena";

    [Header("Tempos (segundos)")]
    [SerializeField] private float fade = 0.8f;
    [SerializeField] private float distanciaSubida = 30f;

    [Header("Entrada da primeira frase")]
    [SerializeField] private float atrasoInicial = 0.5f; // espera a cena terminar de carregar
    [SerializeField] private float fadePrimeira = 1.5f;

    [Header("Texto de pular")]
    [SerializeField, Range(0f, 1f)] private float momentoPular = 0.6f; // ponto da 1ª frase em que começa a aparecer
    [SerializeField] private float fadePular = 1f;

    private Vector2 posicaoOriginal;
    private bool avancar;
    private bool pular;

    [SerializeField] private Fade sceneTransition;

    private void Start()
    {
        Time.timeScale = 1f;

        posicaoOriginal = textoPrincipal.rectTransform.anchoredPosition;
        textoPrincipal.text = "";
        textoPrincipal.alpha = 0f;
        textoPular.text = "Espaço / A: avançar    Esc / Start: pular";
        MostrarTextoPular();

        StartCoroutine(Sequencia());
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.spaceKey.wasPressedThisFrame) avancar = true;
            if (teclado.escapeKey.wasPressedThisFrame) pular = true;
        }

        foreach (var controle in Gamepad.all)
        {
            if (controle.buttonSouth.wasPressedThisFrame) avancar = true;
            if (controle.startButton.wasPressedThisFrame) pular = true;
        }
    }

    private IEnumerator Sequencia()
    {
        // Os primeiros frames da cena podem engasgar e "engolir" o fade
        yield return null;
        yield return Esperar(atrasoInicial);

        bool primeira = true;

        foreach (var frase in falas)
        {
            if (pular) break;

            avancar = false;
            textoPrincipal.text = frase.texto;

            float entrada = primeira ? fadePrimeira : fade;
            primeira = false;

            Animar(0f, 1f, entrada);
            yield return Esperar(entrada + frase.tempo);

            avancar = false;
            Animar(textoPrincipal.alpha, 0f, fade);
            yield return Esperar(fade);
        }

        LeanTween.cancel(gameObject);
        sceneTransition.StartFade(proximaCena);
    }

    // Começa invisível e surge suavemente durante a primeira frase
    private void MostrarTextoPular()
    {
        textoPular.alpha = 0f;

        float atraso = falas.Length > 0
            ? atrasoInicial + fadePrimeira + falas[0].tempo * momentoPular
            : 0f;

        // Usa o próprio objeto do texto, para o cancel das frases não interromper
        LeanTween.value(textoPular.gameObject, 0f, 1f, fadePular)
            .setDelay(atraso)
            .setEase(LeanTweenType.easeInOutQuad)
            .setIgnoreTimeScale(true)
            .setOnUpdate((float v) => textoPular.alpha = v);
    }

    // Fade + leve subida do texto
    private void Animar(float de, float ate, float duracao)
    {
        LeanTween.cancel(gameObject);
        LeanTween.value(gameObject, de, ate, duracao)
            .setEase(LeanTweenType.easeInOutQuad)
            .setIgnoreTimeScale(true)
            .setOnUpdate((float v) =>
            {
                textoPrincipal.alpha = v;
                textoPrincipal.rectTransform.anchoredPosition =
                    posicaoOriginal + Vector2.down * ((1f - v) * distanciaSubida);
            });
    }

    // Espera que pode ser interrompida pelo jogador
    private IEnumerator Esperar(float segundos)
    {
        float t = 0f;
        while (t < segundos && !avancar && !pular)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private void OnDisable()
    {
        LeanTween.cancel(gameObject);
        if (textoPular != null) LeanTween.cancel(textoPular.gameObject);
    }
}