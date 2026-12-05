using System;
using UnityEngine;


public class FinalCardAnimation : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private CanvasGroup background;      
    [SerializeField] private RectTransform cardBg;        
    [SerializeField] private CanvasGroup pingEffect;      

    [Header("Surgimento")]
    [SerializeField] private float duracaoFade = 0.8f;
    [SerializeField] private float escalaInicial = 0.2f;

    [Header("Ping")]
    [SerializeField] private float escalaPing = 1.15f;
    [SerializeField] private float duracaoPing = 0.18f;
    [SerializeField] private int quantidadePings = 2;
    [SerializeField] private float escalaOnda = 1.6f;

    private Vector3 escalaOriginal;

    private void Awake()
    {
        escalaOriginal = cardBg.localScale;
        Preparar();
    }

    [ContextMenu("Testar animação")]
    private void Testar() => Tocar();

    public void Tocar(Action aoTerminar = null)
    {
        gameObject.SetActive(true);
        Preparar();
        background.blocksRaycasts = true;

        // 1. Aparece gradualmente
        LeanTween.alphaCanvas(background, 1f, duracaoFade)
            .setEaseInOutSine()
            .setIgnoreTimeScale(true);

        LeanTween.scale(cardBg, escalaOriginal, duracaoFade)
            .setEaseOutCubic()
            .setIgnoreTimeScale(true)
            .setOnComplete(() => Pingar(aoTerminar));
    }

    // 2. Pulso da carta + onda
    private void Pingar(Action aoTerminar)
    {
        LeanTween.scale(cardBg, escalaOriginal * escalaPing, duracaoPing)
            .setEaseOutQuad()
            .setLoopPingPong(quantidadePings)
            .setIgnoreTimeScale(true)
            .setOnComplete(() => aoTerminar?.Invoke());

        if (pingEffect == null) return;

        RectTransform onda = (RectTransform)pingEffect.transform;
        pingEffect.alpha = 0.8f;
        onda.localScale = escalaOriginal;

        LeanTween.scale(onda, escalaOriginal * escalaOnda, duracaoPing * 3f)
            .setEaseOutQuad()
            .setIgnoreTimeScale(true);

        LeanTween.alphaCanvas(pingEffect, 0f, duracaoPing * 3f)
            .setIgnoreTimeScale(true);
    }

    public void Esconder()
    {
        Preparar();
        gameObject.SetActive(false);
    }

    // Cancela animações em andamento e volta ao estado inicial
    private void Preparar()
    {
        LeanTween.cancel(background.gameObject);
        LeanTween.cancel(cardBg.gameObject);

        background.alpha = 0f;
        background.blocksRaycasts = false;
        cardBg.localScale = escalaOriginal * escalaInicial;

        if (pingEffect != null)
        {
            LeanTween.cancel(pingEffect.gameObject);
            pingEffect.alpha = 0f;
        }
    }
}