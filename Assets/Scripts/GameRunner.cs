using System.Threading.Tasks;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameRunner : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;   // <- arrástralo en el Inspector

    private int _score;
    private float _timeAlive;
    private bool _ended;

    private void Start()
    {
        _score = 0;
        _timeAlive = 0f;
        UpdateUI();
        InvokeRepeating(nameof(AddTick), 1f, 1f);  // +1 punto por segundo
    }

    private void Update()
    {
        if (_ended) return;

        _timeAlive += Time.deltaTime;                 // acumula tiempo
        if (timeText) timeText.text = $"{_timeAlive:0.0}s";  // pinta tiempo
    }

    private void AddTick()
    {
        if (_ended) return;
        _score += 1;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText) scoreText.text = _score.ToString();
        // el timeText ya se actualiza en Update()
    }

    public async void GameOver()
    {
        if (_ended) return;
        _ended = true;

        CancelInvoke(nameof(AddTick));

        var name = PlayerPrefs.GetString("runner_player_name", "Player");
        PlayerPrefs.SetInt("runner_last_score", _score);
        PlayerPrefs.SetFloat("runner_last_time", _timeAlive);   // <- guarda tiempo para Results

        try
        {
            await new FirestoreScoreRepo2().AddAsync(name, _score);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Firestore] No se pudo guardar: {e.Message}");
        }

        SceneManager.LoadScene("Resultados");
    }
}
