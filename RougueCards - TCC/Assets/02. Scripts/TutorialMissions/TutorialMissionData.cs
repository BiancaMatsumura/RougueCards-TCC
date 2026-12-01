using UnityEngine;

[CreateAssetMenu(fileName = "TutorialMissionData", menuName = "ScriptableObjects/TutorialMissionData", order = 1)]
public class TutorialMissionData : ScriptableObject
{
    public string missionName;
    public int missionPlayer; 
    public PlayerTutorialMissionType missionType;
    public int missionReward;
}

public enum PlayerTutorialMissionType
{
    None, Move, Attack, UseCard, UseWeapon, UseAbility, DefeatEnemy, DefeatBoss
}
