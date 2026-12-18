using UnityEngine;

namespace ArmasDestinoPS.Terrains
{
  public class ProceduralTerrain : MonoBehaviour
  {
    [Header("Generation")]
    public int resolution = 513;
    public float scale = 120f;

    [Header("Height")]
    public float heightMultiplier = 0.25f;
    public int octaves = 5;
    public float persistence = 0.5f;
    public float lacunarity = 2f;

    [Header("Randomization")]
    public int seed = 12345;

    [ContextMenu("Generate Terrain")]
    public void Generate()
    {
      Terrain terrain = GetComponent<Terrain>();

      if (terrain == null)
        return;

      TerrainData data = terrain.terrainData;

      int size = resolution;
      float[,] heights = new float[size, size];

      System.Random random = new System.Random(seed);

      float offsetX = random.Next(-100000, 100000);
      float offsetZ = random.Next(-100000, 100000);

      for (int z = 0; z < size; z++)
      {
        for (int x = 0; x < size; x++)
        {
          float amplitude = 1f;
          float frequency = 1f;
          float noiseHeight = 0f;
          float maxHeight = 0f;

          for (int i = 0; i < octaves; i++)
          {
            float sampleX =
              (x + offsetX) / scale * frequency;

            float sampleZ =
              (z + offsetZ) / scale * frequency;

            float noise =
              Mathf.PerlinNoise(sampleX, sampleZ);

            noiseHeight += noise * amplitude;
            maxHeight += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
          }

          heights[z, x] =
            (noiseHeight / maxHeight) * heightMultiplier;
        }
      }

      data.heightmapResolution = size;
      data.SetHeights(0, 0, heights);
    }
  }
}