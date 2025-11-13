using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultsUIRunner : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text lastScoreText;
    [SerializeField] private TMP_Text rankingText;

    [Header("Opciones")]
    [SerializeField] private string collectionName = "highscores";
    [SerializeField] private int topN = 10;

    private FirestoreScoreRepo2 _repo;

    private void Awake()
    {
        _repo = new FirestoreScoreRepo2(collectionName);
    }

    private async void Start()
    {
        // Lee y muestra el último resultado (score + tiempo)
        int lastScore = PlayerPrefs.GetInt("runner_last_score", 0);
        float lastTime = PlayerPrefs.GetFloat("runner_last_time", 0f);
        string playerName = PlayerPrefs.GetString("runner_player_name", "Player");

        lastScoreText.text = $"Jugador: {playerName}\nPuntaje: {lastScore}\nTiempo: {lastTime:0.0}s";

        await LoadTopAsync();
    }

    private async Task LoadTopAsync()
    {
        try
        {
            rankingText.text = "Loading ranking…";
            var top = await _repo.TopAsync(topN);

            if (top == null || top.Count == 0)
            {
                rankingText.text = "No scores yet.";
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < top.Count; i++)
                sb.AppendLine($"{i + 1}. {top[i].name} - {top[i].score}");
            rankingText.text = sb.ToString();
        }
        catch (Exception e)
        {
            rankingText.text = "No se pudo cargar el ranking.";
            Debug.LogError(e);
        }
    }

    public void OnRetry() => SceneManager.LoadScene("Juego");
    public void OnHome()  => SceneManager.LoadScene("Inicio");
}
