using UnityEngine;

// Controls a pair of pipes: moves them left and destroys when off-screen.
public class pipescript : MonoBehaviour
{
    public float speed = 2.5f;
    public float destroyX = -20f; // X position at which the pipe is removed

    // Optional references to top/bottom pipe parts if you need to tweak them in code
    public Transform topPipe;
    public Transform bottomPipe;

    void Start()
    {
        // If explicit children not set, attempt to find common pipe children
        if (topPipe == null || bottomPipe == null)
        {
            foreach (Transform child in transform)
            {
                var name = child.name.ToLower();
                if (name.Contains("top") && topPipe == null) topPipe = child;
                if (name.Contains("bottom") && bottomPipe == null) bottomPipe = child;
            }
        }
    }

    void Update()
    {
        // Move left every frame
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Destroy when far off-screen
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    // Allows runtime control of pipe speed (e.g., stop on game over)
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    // Convenience to halt movement
    public void Stop()
    {
        speed = 0f;
    }
}
