using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartUIRunner : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text warningText;

    private void Start()
    {
        warningText.text = "Campo obligatorio*";
        warningText.alpha = 0.6f;

        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(OnPlay);
    }

    private void OnPlay()
    {
        var name = (nameInput.text ?? "").Trim();
        if (string.IsNullOrEmpty(name) || name.Length < 2)
        {
            warningText.text = "Escribe tu nombre (mín. 2)";
            warningText.color = new Color(1f, .85f, .2f);
            return;
        }

        PlayerPrefs.SetString("runner_player_name", name);
        SceneManager.LoadScene("Juego");
    }
}
