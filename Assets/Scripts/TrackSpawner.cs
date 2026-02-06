using UnityEngine;
using System.Collections.Generic;

public class TrackSpawner : MonoBehaviour
{
    public GameObject trackPrefab;
    public GameObject obstaclePrefab;
    public GameObject collectiblePrefab;

    public int initialPieces = 5;
    public float pieceLength = 4f;
    public float speed = 2f;
    public float obstacleChance = .5f;

    private Queue<GameObject> obstacleTrackQueue = new Queue<GameObject>();
    private Queue<GameObject> collectibleTrackQueue = new Queue<GameObject>();
    private float spawnZ = 0f;

    public Material[] obstacleMaterials;
    public int color;

    void Start()
    {
        for(int i = 0; i < initialPieces; i++)
        {
            SpawnPiece();
        }
    }

    void Update()
    {
        foreach (GameObject piece in obstacleTrackQueue)
            piece.transform.Translate(Vector3.back * speed * Time.deltaTime);

        foreach (GameObject collectible in collectibleTrackQueue)
            collectible.transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (obstacleTrackQueue.Peek().transform.position.z < -pieceLength)
        {
            RemovePiece();
            RemoveCollectibles();
            SpawnPiece();
        }
    }

    void SpawnPiece()
    {
        GameObject piece = Instantiate(trackPrefab);
        piece.transform.position = new Vector3(0, -.3f, spawnZ);

        if (Random.value < obstacleChance)
            SpawnObstacle(piece.transform);

        SpawnCollectiblesBetween(spawnZ, piece.transform);

        spawnZ += pieceLength;
        obstacleTrackQueue.Enqueue(piece);
    }

    void SpawnObstacle(Transform parent)
    {
        float[] lanes = { -.5f, -.375f, -.25f, -.125f, 0f, .125f, .25f, .375f, .5f };
        float x = lanes[Random.Range(0, lanes.Length)];

        GameObject obstacle = Instantiate(obstaclePrefab);
        obstacle.transform.SetParent(parent);
        obstacle.transform.localPosition = new Vector3(x, .3f, 0);

        if (obstacleMaterials.Length > 0)
        {
            Renderer r = obstacle.GetComponent<Renderer>();
            if (r != null)
            {
                color = Random.Range(0, obstacleMaterials.Length);
                r.material = obstacleMaterials[color];
            }
        }

        if (Mathf.Approximately(x, 0f))
        {
            Renderer trackRenderer = parent.GetComponent<Renderer>();
            Renderer obstacleRenderer = obstacle.GetComponent<Renderer>();

            if (trackRenderer != null && obstacleRenderer != null)
            {
                float trackWidth = trackRenderer.bounds.size.x;
                float obstacleWidth = obstacleRenderer.bounds.size.x;

                Vector3 scale = obstacle.transform.localScale;
                scale.x *= trackWidth / obstacleWidth;
                obstacle.transform.localScale = scale;
            }
        }
    }

    void SpawnCollectiblesBetween(float pieceZ, Transform parent)
    {
        float[] lanes = { -.5f, -.25f, .25f, .5f };
        float x = lanes[Random.Range(0, lanes.Length)];

        GameObject collectible = Instantiate(collectiblePrefab);
        collectible.transform.SetParent(parent);
        collectible.transform.position = new Vector3(
            x,
            .5f,
            pieceZ + pieceLength/2
        );

        collectibleTrackQueue.Enqueue(collectible);
    }

    void RemovePiece()
    {
        GameObject oldPiece = obstacleTrackQueue.Dequeue();
        Destroy(oldPiece);
    }

    void RemoveCollectibles()
    {
        int count = collectibleTrackQueue.Count;

        for (int i = 0; i < count; i++)
        {
            GameObject collectible = collectibleTrackQueue.Dequeue();

            if (collectible.transform.position.z < -pieceLength)
            {
                Destroy(collectible);
            }
            else
            {
                collectibleTrackQueue.Enqueue(collectible);
            }
        }
    }
}
