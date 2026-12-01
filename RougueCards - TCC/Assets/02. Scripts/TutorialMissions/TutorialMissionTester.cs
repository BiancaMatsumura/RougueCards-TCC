using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialMissionTester : MonoBehaviour
{
    [Header("Player 01")]
    [SerializeField] private Key player01Key = Key.Numpad1;
    [SerializeField] private PlayerTutorialMissionType player01Mission = PlayerTutorialMissionType.Move;

    [Header("Player 02")]
    [SerializeField] private Key player02Key = Key.Numpad2;
    [SerializeField] private PlayerTutorialMissionType player02Mission = PlayerTutorialMissionType.Move;

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (WasPressed(keyboard, player01Key))
            TutorialEvents.Report(1, player01Mission);

        if (WasPressed(keyboard, player02Key))
            TutorialEvents.Report(2, player02Mission);
    }

    private bool WasPressed(Keyboard keyboard, Key key)
    {
        // Key.None não corresponde a nenhuma tecla e daria erro
        return key != Key.None && keyboard[key].wasPressedThisFrame;
    }
}