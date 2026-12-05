using TMPro;
using UnityEngine;

public class BossRequirementsUI : MonoBehaviour
{
    [SerializeField] private GameObject painel;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text nivelText;
    [SerializeField] private TMP_Text abatesText;
    [SerializeField] private TMP_Text tempoText;

    [SerializeField] private Color corPendente = Color.white;
    [SerializeField] private Color corCompleto = Color.green;

    public void Atualizar(ArcanoMaior boss, int nivel, int abates, float tempo)
    {
        painel.SetActive(true);
        titulo.text = $"Para invocar {boss.bossName}";

        AtualizarLinha(nivelText, boss.xpStageRequired > 0, nivel >= boss.xpStageRequired,
            $"Nível {Mathf.Min(nivel, (int)boss.xpStageRequired)}/{boss.xpStageRequired}");

        AtualizarLinha(abatesText, boss.killsRequired > 0, abates >= boss.killsRequired,
            $"Abates {Mathf.Min(abates, (int)boss.killsRequired)}/{boss.killsRequired}");

        int restante = Mathf.CeilToInt(Mathf.Max(0f, boss.timeRequired - tempo));
        AtualizarLinha(tempoText, boss.timeRequired > 0, restante == 0,
            $"Sobreviva {restante / 60:00}:{restante % 60:00}");
    }

    public void Esconder()
    {
        painel.SetActive(false);
    }

    private void AtualizarLinha(TMP_Text linha, bool ativo, bool completo, string texto)
    {
        // Requisito zerado no ArcanoMaior não aparece
        linha.gameObject.SetActive(ativo);
        if (!ativo) return;

        linha.text = completo ? $"<s>{texto}</s>" : texto;
        linha.color = completo ? corCompleto : corPendente;
    }
}