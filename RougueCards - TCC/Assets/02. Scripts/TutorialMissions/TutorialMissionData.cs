using UnityEngine;

[CreateAssetMenu(fileName = "TutorialMissionData", menuName = "ScriptableObjects/TutorialMissionData", order = 1)]
public class TutorialMissionData : ScriptableObject
{
    public string missionName;
    public int PlayerID; 
    public PlayerTutorialMissionType missionType;
    public int XPReward;
}

public enum PlayerTutorialMissionType
{
    Move, Attack, SelectCard, UseWeapon, UseAbility, DefeatEnemy, DefeatBoss, TakeXP, TakeLife, DefeatSpecialEnemy, UseSpecialAbility
}
