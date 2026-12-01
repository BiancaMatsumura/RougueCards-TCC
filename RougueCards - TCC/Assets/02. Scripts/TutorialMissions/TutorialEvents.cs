using System;

public static class TutorialEvents
{
    public static event Action<int, PlayerTutorialMissionType> ActionPerformed;

    public static void Report(int playerID, PlayerTutorialMissionType type)
    {
        ActionPerformed?.Invoke(playerID, type);
    }
}