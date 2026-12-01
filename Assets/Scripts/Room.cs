using System;
using UnityEngine;

public class Room : MonoBehaviour
{

    

    [Header("Doors")]
    [SerializeField] GameObject topDoor;
    [SerializeField] GameObject bottomDoor;
    [SerializeField] GameObject leftDoor;
    [SerializeField] GameObject rightDoor;

    [Header("Doors Colliders")]

    [SerializeField] private BoxCollider2D topDoorCollider;
    [SerializeField] private BoxCollider2D bottomDoorCollider;
    [SerializeField] private BoxCollider2D leftDoorCollider;
    [SerializeField] private BoxCollider2D rightDoorCollider;

    [Header("Doors SpirteRenderer")]
    [SerializeField] private SpriteRenderer topDoorRenderer;
    [SerializeField] private SpriteRenderer bottomDoorRenderer;
    [SerializeField] private SpriteRenderer leftDoorRenderer;
    [SerializeField] private SpriteRenderer rightDoorRenderer;

    [Header("Doors Graphics")]

    [SerializeField] private Sprite closedDoorSprite;
    [SerializeField] private Sprite openDoorSprite;

    public Vector2Int RoomIndex { get; set; }

    public Enemy_Respowner enemySpawner;

    

    public void OpenDoor(Vector2Int direction)
    {
        if (direction == Vector2.up)
        {
            topDoorRenderer.sprite = openDoorSprite;
            topDoorCollider.enabled = false;
        }

        if (direction == Vector2.down)
        {
            bottomDoorRenderer.sprite = openDoorSprite;
            bottomDoorCollider.enabled = false;
        }

        if (direction == Vector2.right)
        {
            rightDoorRenderer.sprite = openDoorSprite;
            rightDoorCollider.enabled = false;
        }

        if (direction == Vector2.left)
        {
            leftDoorRenderer.sprite = openDoorSprite;
            leftDoorCollider.enabled = false;
        }
    }

    public void CloseDoor(Vector2Int direction)
    {
        if (direction == Vector2.up)
        {
            topDoorRenderer.sprite = closedDoorSprite;
            topDoorCollider.enabled = true;
        }

        if (direction == Vector2.down)
        {
            bottomDoorRenderer.sprite = closedDoorSprite;
            bottomDoorCollider.enabled = true;
        }

        if (direction == Vector2.right)
        {
            rightDoorRenderer.sprite = closedDoorSprite;
            rightDoorCollider.enabled = true;
        }

        if (direction == Vector2.left)
        {
            leftDoorRenderer.sprite = closedDoorSprite;
            leftDoorCollider.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Coś dotknęło pokoju: " + collision.gameObject.name);
        if (collision.CompareTag("Player"))
        {
            CameraController.instance.MoveCameraToRoom(transform.position);

        }

        if (collision.CompareTag("Player"))
        {
            Debug.Log("Gracz wszedł do pokoju");
            
        }
        if (enemySpawner != null)
        {
            enemySpawner.SpawnEnemies();
        }
        else
        {
            Debug.LogWarning("Nie przypisano skryptu spawnera do pokoju!");
        }
    }

    
}
