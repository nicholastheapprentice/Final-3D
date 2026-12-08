using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;
    [SerializeField] private TMP_Text _timerText;

    [SerializeField] private GameObject _liveScoreUI;
    [SerializeField] private TMP_Text _liveCommonText;
    [SerializeField] private TMP_Text _liveUncommonText;
    [SerializeField] private TMP_Text _liveRareText;
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;
    [SerializeField] private TMP_Text _finalScoreText;

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private int _displayedSeconds = -1;
    private bool _runGame;

    public int TotalPoints => _commonPoints + 2 * _uncommonPoints + 3 * _rarePoints;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        _timeRemaining = _maxTimeSeconds;
        UpdateTimerText();
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining = Mathf.Max(0f, _timeRemaining - Time.deltaTime);
            UpdateTimerText();

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        _timeRemaining = _maxTimeSeconds;
        UpdateTimerText();
        SetGameEnabled(true);
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.CeilToInt(_timeRemaining);
        if (_timerText != null && seconds != _displayedSeconds)
        {
            _timerText.text = $"Time: {seconds}";
            _displayedSeconds = seconds;
        }
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        _finalCommonText.text = $"{_commonPoints} common";
        _finalUncommonText.text = $"{_uncommonPoints} uncommon";
        _finalRareText.text = $"{_rarePoints} rare";
        _finalScoreText.text = $"Final score: {TotalPoints}";
        _gameOverUI.SetActive(true);
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
        _liveScoreUI.SetActive(enabled);
    }

    public void CollectItem(ItemRarity rarity) => ChangeItemCount(rarity, 1);

    public void RemoveItem(ItemRarity rarity) => ChangeItemCount(rarity, -1);

    private void ChangeItemCount(ItemRarity rarity, int change)
    {
        switch (rarity)
        {
            case ItemRarity.Common:
                _commonPoints = Mathf.Max(0, _commonPoints + change);
                break;
            case ItemRarity.Uncommon:
                _uncommonPoints = Mathf.Max(0, _uncommonPoints + change);
                break;
            case ItemRarity.Rare:
                _rarePoints = Mathf.Max(0, _rarePoints + change);
                break;
        }

        UpdatePointsText();
    }

    private void UpdatePointsText()
    {
        _liveCommonText.text = $"Common  {_commonPoints} ({_commonPoints} pts)";
        _liveUncommonText.text = $"Uncommon  {_uncommonPoints} ({2 * _uncommonPoints} pts)";
        _liveRareText.text = $"Rare  {_rarePoints} ({3 * _rarePoints} pts)";
    }
}
