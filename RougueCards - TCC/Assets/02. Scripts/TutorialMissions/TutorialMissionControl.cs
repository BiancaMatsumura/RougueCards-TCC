using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialMissionControl : MonoBehaviour
{
    [Header("Jogador")]
    [SerializeField, Range(1, 2)] private int playerID = 1;
    [SerializeField] private EnterPlayersUI enterPlayersUI;

    [Header("Missões")]
    [SerializeField] private TutorialMissionData[] missions;
    [SerializeField] private Transform contents;
    [SerializeField] private TMP_Text textPrefab;
    [SerializeField] private TextAlignmentOptions alignment = TextAlignmentOptions.Left;

    [Header("Recompensa")]
    [SerializeField] private PlayerProgress playerProgress;

    private readonly Dictionary<TutorialMissionData, TMP_Text> _pending = new();
    private bool _started;

    public event Action<int, TutorialMissionData> MissionCompleted;
    public event Action<int> AllMissionsCompleted;

    private void OnEnable()
    {
        enterPlayersUI.OnTransitionComplete += HandlePlayerJoined;
        TutorialEvents.ActionPerformed += HandleAction;
    }

    private void OnDisable()
    {
        if (enterPlayersUI != null)
            enterPlayersUI.OnTransitionComplete -= HandlePlayerJoined;

        TutorialEvents.ActionPerformed -= HandleAction;
    }

    private void HandlePlayerJoined()
    {
        if (_started) return;
        _started = true;

        CreateMissionList();
    }

    private void CreateMissionList()
    {
        foreach (var mission in missions)
        {
            if (mission.PlayerID != playerID || _pending.ContainsKey(mission))
                continue;

            TMP_Text label = Instantiate(textPrefab, contents);
            label.alignment = alignment;
            label.text = playerID == 1
                ? $"- {mission.missionName}"
                : $"{mission.missionName} -";

            _pending.Add(mission, label);
        }
    }

    private void HandleAction(int actionPlayerID, PlayerTutorialMissionType type)
    {
        if (!_started || actionPlayerID != playerID || _pending.Count == 0) return;

        // Só cria a lista se houver alguma missão para concluir
        List<TutorialMissionData> completed = null;

        foreach (var mission in _pending.Keys)
        {
            if (mission.missionType == type)
                (completed ??= new List<TutorialMissionData>()).Add(mission);
        }

        if (completed == null) return;

        foreach (var mission in completed)
        {
            // Se outra chamada já concluiu esta missão, pula (evita pagar duas vezes)
            if (!_pending.TryGetValue(mission, out TMP_Text label))
                continue;

            _pending.Remove(mission);
            label.text = $"<s>{label.text}</s>"; // risca o texto

            GiveReward(mission);
            MissionCompleted?.Invoke(playerID, mission);

            if (_pending.Count == 0)
                AllMissionsCompleted?.Invoke(playerID);
        }
    }

    private void GiveReward(TutorialMissionData mission)
    {
        if (mission.XPReward <= 0) return;

        if (playerProgress == null)
        {
            Debug.LogWarning($"[Tutorial] PlayerProgress não definido em {name}.", this);
            return;
        }

        Debug.Log($"[Tutorial] P{playerID} concluiu '{mission.missionName}': +{mission.XPReward} XP");
        playerProgress.AddXP(mission.XPReward);
    }
}