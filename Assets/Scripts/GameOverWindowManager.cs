using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameOverWindowManager : MonoBehaviour
{
    private IHealthProvider _playerHealthProvider;
    private PlayerInputs _playerInputs;
    [SerializeField] private TextMeshProUGUI _textMeshPro;

    private bool _isMenuOpen = false;
    private bool _isPlayerDead = false;
    private void Awake()
    {
        _playerInputs = new PlayerInputs();
    }
    void Start()
    {
        _playerInputs.Player.Pause.Enable();
        _playerInputs.Player.Pause.performed += GameMenu;
        _playerHealthProvider = GameObject.FindGameObjectWithTag("Player").GetComponent<IHealthProvider>();
        _playerHealthProvider.OnDied += PlayerDeathHandler;
        _playerHealthProvider.OnRevived += PlayerReviveHandler;

        gameObject.SetActive(false);
    }

    private void PlayerDeathHandler()
    {
        Debug.Log("[GameOver] Player Death Handle");
        _isMenuOpen = true;
        _isPlayerDead = true;
        _textMeshPro.text = "GAME OVER";
        GameManager.PlayerLiveStatusUpdate(true);
        gameObject.SetActive(true);
    }
    private void PlayerReviveHandler(float current, float max)
    {
        _isMenuOpen = false;
        _isPlayerDead = false;
        GameManager.PlayerLiveStatusUpdate(false);
        gameObject.SetActive(false);

    }
    private void GameMenu(InputAction.CallbackContext context)
    {
        if (_isPlayerDead) return;
        Debug.Log("[GameOver] Esc is pressed");
        _isMenuOpen = !_isMenuOpen;
        if (_isMenuOpen)
        {
            _textMeshPro.text = "GAME MENU";
            GameManager.GameStateUpdate(true);
            gameObject.SetActive(true);
        }
        else
        {
            GameManager.GameStateUpdate(false);
            gameObject.SetActive(false);
        }
    }
    public void ExitGame() => Application.Quit();
}
