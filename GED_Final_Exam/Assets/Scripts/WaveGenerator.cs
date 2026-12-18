using UnityEngine;

public class WaveGenerator : MonoBehaviour
{
    public GameObject[] EnemyWavePrefabs;
    public int shapeCount = 1;

    public Vector2 minBounds = new Vector2(0, 2);
    public Vector2 maxBounds = new Vector2(0, 4);

}