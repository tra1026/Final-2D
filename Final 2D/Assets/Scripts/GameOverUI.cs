using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text commonText;
    [SerializeField] private TMP_Text uncommonText;
    [SerializeField] private TMP_Text rareText;
    [SerializeField] private TMP_Text totalText;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        commonText.text = $"common: {commonPoints}";
        uncommonText.text = $"uncommon: {uncommonPoints}";
        rareText.text = $"rare: {rarePoints}";
        totalText.text = _itemString + finalPoints;
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
