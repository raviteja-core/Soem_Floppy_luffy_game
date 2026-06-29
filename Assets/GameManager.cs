using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Backing field for the singleton instance
    private static GameManager _instance;

    // Robust Instance accessor: finds existing instance, or creates one at runtime and attempts to wire common references.
    public static GameManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            // Try find active in-scene first
            _instance = FindObjectOfType<GameManager>();
            if (_instance != null) return _instance;

            // Try find inactive or asset instances
            var all = Resources.FindObjectsOfTypeAll<GameManager>();
            if (all != null && all.Length > 0)
            {
                _instance = all[0];
                return _instance;
            }

            // As a last resort, create a GameObject and attach GameManager so GameOver can function
            Debug.LogWarning("GameManager.Instance: No GameManager found in scene. Creating a runtime GameManager.");
            var go = new GameObject("GameManager");
            _instance = go.AddComponent<GameManager>();

            // Attempt to wire common references automatically
            var goPanel = GameObject.Find("GameOverPanel") ?? GameObject.Find("GameOver") ?? GameObject.FindWithTag("GameOver");
            if (goPanel != null) _instance.gameOverPanel = goPanel;

            var scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null) _instance.scoreText = scoreObj.GetComponent<Text>();

            _instance.spawner = FindObjectOfType<PipeSpawnScript>();

            return _instance;
        }
        private set { _instance = value; }
    }

    public Text scoreText;
    public GameObject gameOverPanel;
    public PipeSpawnScript spawner;

    int score;

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    void Start()
    {
        score = 0;
        UpdateUI();
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        Debug.Log("GameManager: GameOver called");

        // Stop spawning and halt existing pipes
        if (spawner != null)
        {
            spawner.StopEverything();
        }
        else
        {
            // Fallback: stop any pipes found in scene
            var pipes = FindObjectsOfType<pipescript>();
            foreach (var p in pipes) p.Stop();
        }

        // Show game over UI
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            // Try find common names as a fallback
            var go = GameObject.Find("GameOverPanel") ?? GameObject.Find("GameOver") ?? GameObject.FindWithTag("GameOver");
            if (go != null)
            {
                go.SetActive(true);
                Debug.Log("GameManager: Activated fallback game over panel '" + go.name + "'.");
            }
            else
            {
                Debug.LogWarning("GameManager: gameOverPanel is not assigned and no fallback was found.");
            }
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
