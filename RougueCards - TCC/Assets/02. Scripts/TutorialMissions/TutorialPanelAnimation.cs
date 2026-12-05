using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialPanelAnimation : MonoBehaviour
{
    [SerializeField] private EnterPlayersUI enterPlayersUI;
    [SerializeField] private Animator animator;

    [Header("Saída")]
    [SerializeField] private TutorialMissionControl[] missionControls;
    [SerializeField, Min(0f)] private float hideDelay = 1.5f;

    [SerializeField] private CanvasGroup canvasGroup;

    private readonly HashSet<int> _finishedPlayers = new();
    private bool _hideStarted;

    private void OnEnable()
    {
        enterPlayersUI.OnTransitionComplete += Show;

        foreach (var control in missionControls)
            control.AllMissionsCompleted += HandlePlayerFinished;
    }

    private void OnDisable()
    {
        if (enterPlayersUI != null)
            enterPlayersUI.OnTransitionComplete -= Show;

        foreach (var control in missionControls)
        {
            if (control != null)
                control.AllMissionsCompleted -= HandlePlayerFinished;
        }
    }

    private void Show()
    {
        animator.SetTrigger("Show");
    }

    private void HandlePlayerFinished(int playerID)
    {
        _finishedPlayers.Add(playerID);

        if (_hideStarted || _finishedPlayers.Count < missionControls.Length)
            return;

        _hideStarted = true;
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        // Tempo para ver a última missão riscada
        yield return new WaitForSeconds(hideDelay);

        animator.SetTrigger("Hide");
    }

    public void HidePanelQuickly()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void ShowPanelQuickly()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }


}