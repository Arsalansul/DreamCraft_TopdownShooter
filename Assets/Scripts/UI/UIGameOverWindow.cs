using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameOverWindow : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Transform windowParent;

    void Start()
    {
        restartButton.onClick.AddListener(OnRestartClicked);
        GameEvents.OnGameOver += Show;
    }

    private void Show()
    {
        windowParent.gameObject.SetActive(true);
    }

    private void OnRestartClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy()
    {
        restartButton.onClick.RemoveAllListeners();
        GameEvents.OnGameOver -= Show;
    }
}