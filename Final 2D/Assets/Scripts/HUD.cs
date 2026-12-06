using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    // Add member variables for all of the Text you'll need to update.

    readonly List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    public void SetRequiredItems(List<GameObject> items)
    {
        foreach (var item in items)
        {
            var row = Instantiate(_checklistItemPrefab, _checklistParent);
            row.SetItem(item);
            _checklistItems.Add(row);
        }
    }

    public void KickedItem(GameObject item)
    {
        foreach (var row in _checklistItems)
            if (row._requiredItem == item) row.FoundItem();
    }

    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = $"Common:{commonPoints}";
        _uncommonPointsText.text = $"Uncommon: {uncommonPoints}";
        _rarePointsText.text = $"Rare: {rarePoints}";
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        timerText.text = Mathf.Max(0f, timeLeft).ToString("0.00");
    }
}