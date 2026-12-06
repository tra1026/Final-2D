using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare

}

public class GameController : MonoBehaviour
{
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private AudioClip _backgroundMusic;
    [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.25f;
    private AudioSource _musicSource;
    // Add a member variable that's a LIST (or ARRAY) of all of the objects
    //      that the player is required to kick.
    // This variable should be editable from the inspector.

    [SerializeField] List<GameObject> requiredItems = new List<GameObject>();
    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;
    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    private void Start()
    {
        SetGameEnabled(false);

        _hud.SetRequiredItems(requiredItems);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            _hud.UpdateTimerText(_timeRemaining);

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void StartGame()
    {
        _startGameUI.gameObject.SetActive(false);
        _gameOverUI.gameObject.SetActive(false);

        SetGameEnabled(true);
        PlayBackgroundMusic();

        _commonPoints = 0;
        _uncommonPoints = 0;
        _rarePoints = 0;
        _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);

        _timeRemaining = _maxTimeSeconds;
        _hud.UpdateTimerText(_timeRemaining);
    }

    private void PlayBackgroundMusic()
    {
        if (_backgroundMusic == null)
            return;

        if (_musicSource == null)
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;
            _musicSource.clip = _backgroundMusic;
            _musicSource.volume = _musicVolume;
        }

        if (!_musicSource.isPlaying)
            _musicSource.Play();
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);

        int total = _commonPoints + 2 * _uncommonPoints + 3 * _rarePoints;

        _gameOverUI.Activate(_commonPoints, _uncommonPoints, _rarePoints, total);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void SetGameEnabled(bool enabled)
    {
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // You will need to ADD PARAMETERS to this method to represent the GameObject
    //  kicked and the rarity of that object.
    public void Kicked(GameObject item, ItemRarity rarity)
    {
        if (!_runGame) return;
        switch (rarity)
        {
            case ItemRarity.Common:
                _commonPoints++;
                break;
            case ItemRarity.Uncommon:
                _uncommonPoints++;
                break;
            case ItemRarity.Rare:
                _rarePoints++;
                break;
        }
        _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);
        _hud.KickedItem(item);
    }
}
