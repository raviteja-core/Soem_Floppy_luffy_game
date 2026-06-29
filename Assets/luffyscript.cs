using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.SceneManagement;

// Consolidated Flappy Bird scripts in a single file as requested.

public class PlayerController : MonoBehaviour
{
    public float flapForce = 200f;
    public Rigidbody2D rb;
    public Animator animator;
    public AudioSource flapSound;

    bool isAlive = true;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isAlive) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Flap();
        }
    }

    public void Flap()
    {
        if (rb == null) return;
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * flapForce);
        if (animator) animator.SetTrigger("Flap");
        if (flapSound) flapSound.Play();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive) return;
        isAlive = false;
        // Try singleton first, fallback to a scene search so GameOver still happens
        var gm = GetGameManager();
        if (gm != null)
        {
            gm.GameOver();
        }
        else
        {
            Debug.LogWarning("PlayerController: GameManager not found (Instance null and scene search failed). GameOver will not run.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAlive) return;

        Debug.Log("PlayerController: OnTriggerEnter2D with '" + other.gameObject.name + "' tag='" + other.gameObject.tag + "'.");

        // If this trigger is the scoring trigger, ignore it
        if (other.GetComponent<PipeMiddleScript>() != null)
        {
            Debug.Log("PlayerController: Ignoring scoring trigger.");
            return;
        }

        // Otherwise treat as fatal collision
        isAlive = false;
        var gm = GetGameManager();
        if (gm != null)
        {
            gm.GameOver();
        }
        else
        {
            Debug.LogWarning("PlayerController: GameManager not found (Instance null and scene search failed). GameOver will not run (trigger).");
        }
    }

    // Robust GameManager lookup: instance, active in-scene, or inactive via Resources
    GameManager GetGameManager()
    {
        if (GameManager.Instance != null) return GameManager.Instance;
        var gm = FindObjectOfType<GameManager>();
        if (gm != null) return gm;
        // Try find inactive GameManager objects
        var all = Resources.FindObjectsOfTypeAll<GameManager>();
        return all.FirstOrDefault();
    }
}

public class Pipe : MonoBehaviour
{
    public float speed = 2.5f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -20f)
        {
            Destroy(gameObject);
        }
    }
}

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 1.5f;
    public float minY = -1.2f;
    public float maxY = 1.8f;
    public float spawnX = 10f;

    bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(1f);
        while (spawning)
        {
            SpawnPipe();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    void SpawnPipe()
    {
        if (pipePrefab == null) return;
        float y = Random.Range(minY, maxY);
        Instantiate(pipePrefab, new Vector3(spawnX, y, 0f), Quaternion.identity);
    }

    public void StopSpawning()
    {
        spawning = false;
    }
}

public class ScoreZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }
}

