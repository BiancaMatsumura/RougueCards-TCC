using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System;

public class CardController
{
    public event Action<CardData> OnPickUp;

    private readonly MonoBehaviour host;
    private readonly VisualElement card;
    private readonly VisualElement front;
    private readonly VisualElement back;
    private readonly Button flipButton;
    private readonly Button pickUpButton;
    private readonly CardData data;

    private bool isFlipped = false;
    private bool isAnimating = false;
    private bool picked = false;
    private Coroutine flipRoutine;

    private void TryFlip()
    {
        if (isAnimating || picked) return;
        flipRoutine = host.StartCoroutine(Flip());
    }
    public CardController(MonoBehaviour host, VisualElement root, CardData data, int slotIndex)
    {
        this.host = host;
        this.data = data;

        var slotName = $"Slot{slotIndex}";
        card = root.Q<VisualElement>(slotName);
        var panel = root.Q<VisualElement>($"{slotName}Panel");

        front = card.Q<VisualElement>("front");
        back = card.Q<VisualElement>("back");

        flipButton = panel.Q<Button>("flip");
        pickUpButton = panel.Q<Button>("pickUp");


        //---------------------------------//

        PopulateFront(front, data);
        ResetVisual();

        flipButton.clicked += TryFlip;
        pickUpButton.clicked += PickUp;
        card.RegisterCallback<ClickEvent>(OnCardClicked);

        Debug.Log($"[CARD SPAWN] {data.cardName} | Weapon: {data.rangedWeapon}");
    }


    private void ResetVisual()
    {
        front.style.display = DisplayStyle.Flex;
        back.style.display = DisplayStyle.None;
        card.style.scale = new Scale(Vector3.one);
    }

    private void OnCardClicked(ClickEvent evt) => TryFlip();

    private void PickUp()
    {
        if (picked) return;
        picked = true;

        Debug.Log($"[CARD PICK] {data.cardName} | Weapon: {data.rangedWeapon}");
        OnPickUp?.Invoke(data);
    }

    public void Dispose()
    {
        flipButton.clicked -= TryFlip;
        pickUpButton.clicked -= PickUp;
        card.UnregisterCallback<ClickEvent>(OnCardClicked);
        OnPickUp = null;

        if (flipRoutine != null && host != null)
            host.StopCoroutine(flipRoutine);

        ResetVisual();
    }



    private void PopulateFront(VisualElement side, CardData d)
    {
        var nameLabel = side.Q<Label>("CardName");
        var imageEl = side.Q<VisualElement>("cardImage");

        if (nameLabel != null)
            nameLabel.text = d.cardName;

        if (imageEl != null && d.cardImage != null)
            imageEl.style.backgroundImage = new StyleBackground(d.cardImage);
    }

    private void PopulateBack(VisualElement side, CardData d)
    {
        var descLabel = side.Q<Label>("CardDescription");
        if (descLabel != null)
            descLabel.text = d.description;
    }

    public void FocusFlip() => flipButton.Focus();

    private IEnumerator Flip()
    {
        isAnimating = true;

        yield return Animate(1f, 0f, 0.2f);

        isFlipped = !isFlipped;
        front.style.display = isFlipped ? DisplayStyle.None : DisplayStyle.Flex;
        back.style.display = isFlipped ? DisplayStyle.Flex : DisplayStyle.None;

        if (isFlipped)
            PopulateBack(back, data);
        else
            PopulateFront(front, data);

        yield return Animate(0f, 1f, 0.2f);

        isAnimating = false;
        flipButton.Focus();
    }

    private IEnumerator Animate(float from, float to, float duration)
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float scale = Mathf.SmoothStep(from, to, time / duration);
            card.style.scale = new Scale(new Vector3(scale, 1, 1));
            yield return null;
        }
    }
}