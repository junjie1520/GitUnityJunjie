using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private BaseBehaviour _base;
    [SerializeField] private TurretPlacementManager _tpManager;
    [SerializeField] private TextMeshProUGUI _moneyText;
    [SerializeField] private TextMeshProUGUI _waveText;
    [SerializeField] private TextMeshProUGUI _saveText;
    [SerializeField] private TextMeshProUGUI _notifyText;
    [SerializeField] private GameObject _menu;
    [SerializeField] private TextMeshProUGUI _menuTitle;
    [SerializeField] private GameObject _continueButton;
    private Coroutine _saveCoroutine;
    private Coroutine _notifyCoroutine;

    void OnEnable()
    {
        _gameManager.OnMoneyChange += UpdateMoney;
        _gameManager.OnGameSaveLoad += SaveLoad;
        _gameManager.OnGameEnd += EndMenu;
        _waveManager.OnWaveChanged += UpdateWave;
        _tpManager.OnNotify += Notify;
        _continueButton.SetActive(false);
        _menu.SetActive(false);
    }

    void OnDisable()
    {
        _gameManager.OnMoneyChange -= UpdateMoney;
        _gameManager.OnGameSaveLoad -= SaveLoad;
        _gameManager.OnGameEnd -= EndMenu;
        _waveManager.OnWaveChanged -= UpdateWave;
        _tpManager.OnNotify -= Notify;
    }

    private void UpdateMoney(int money)
    {
        _moneyText.text = money.ToString()+"€";
    }

    private void UpdateWave(int wave, int waveRemaining)
    {
        _waveText.text = "Waves: "+wave.ToString()+"/"+waveRemaining.ToString();
    }

    private void SaveLoad(string text)
    {
        if (_saveCoroutine != null) StopCoroutine(_saveCoroutine);
        _saveCoroutine = StartCoroutine(TypeText(text));
    }

    private void Notify(string text)
    {
        if (_notifyCoroutine != null) StopCoroutine(_notifyCoroutine);
        _notifyCoroutine = StartCoroutine(ShowNotify(text));
    }

    private IEnumerator TypeText(string text)
    {
        _saveText.text = "";
        for (int i = 1; i <= text.Length; i++)
        {
            _saveText.text = text.Substring(0, i);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(3f);
        for (int i = text.Length - 1; i >= 0; i--)
        {
            _saveText.text = text.Substring(0, i);
            yield return new WaitForSeconds(0.05f);
        }
        _saveCoroutine = null;
    }

    private IEnumerator ShowNotify(string text)
    {
        _notifyText.text = text;
        yield return new WaitForSeconds(2f);
        _notifyText.text = "";
        _notifyCoroutine = null;
    }

    private void EndMenu(bool win)
    {
        if (win)
        {
            _menuTitle.text = "You Win!";
        }
        else
        {
            _menuTitle.text = "You Lose...";
        }
        _menu.SetActive(true);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        _menuTitle.text = "Paused";
        _menu.SetActive(true);
        _continueButton.SetActive(true);
    }

    public void Continue()
    {
        Time.timeScale = 1f;
        _menu.SetActive(false);
        _continueButton.SetActive(false);
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelector");
    }
}
