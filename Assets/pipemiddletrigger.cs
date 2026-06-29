using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;

    // Start is called before the first frame update
    void Start()
    {
        // Try find by tag first, then by type as a fallback
        var logicObj = GameObject.FindGameObjectWithTag("Logic");
        if (logicObj != null)
        {
            logic = logicObj.GetComponent<LogicScript>();
        }

        if (logic == null)
        {
            logic = FindObjectOfType<LogicScript>();
        }

        if (logic == null)
        {
            Debug.LogWarning("PipeMiddleScript: No LogicScript found in scene. Scoring will not work.");
        }
        else
        {
            Debug.Log("PipeMiddleScript: Found LogicScript on '" + logic.gameObject.name + "'.");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("PipeMiddleScript: OnTriggerEnter2D with '" + collision.gameObject.name + "' tag='" + collision.gameObject.tag + "' layer=" + collision.gameObject.layer);

        // Ensure we have the logic reference at runtime
        if (logic == null)
        {
            logic = FindObjectOfType<LogicScript>();
            if (logic == null)
            {
                Debug.LogWarning("PipeMiddleScript: No LogicScript, cannot add score.");
                return;
            }
            Debug.Log("PipeMiddleScript: Found LogicScript on '" + logic.gameObject.name + "' during trigger.");
        }

        // Some colliders may be children of the player; check attachedRigidbody and root as well
        GameObject collidedObj = collision.attachedRigidbody != null ? collision.attachedRigidbody.gameObject : collision.gameObject;

        bool isPlayer = collidedObj.CompareTag("Player") || collision.transform.root.CompareTag("Player");

        // Also accept known player name or common player components if the tag wasn't set
        if (!isPlayer)
        {
            if (collidedObj.name.ToLower().Contains("luffy"))
            {
                isPlayer = true;
                Debug.Log("PipeMiddleScript: Detected player by name 'luffy'.");
            }
            else if (collidedObj.GetComponent<PlayerController>() != null)
            {
                isPlayer = true;
                Debug.Log("PipeMiddleScript: Detected player by PlayerController component.");
            }
        }

        if (isPlayer)
        {
            Debug.Log("PipeMiddleScript: Player passed trigger — adding score.");
            logic.addScore(1);
        }

    }
}