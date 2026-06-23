using System.Collections.Generic;
using Godot;

namespace psioniccloudgodot.MatchingCubes;

public class Marching
{
    private Vector3[] m_VertexBuffer = new Vector3[3];
    
    private int _configIndex = 1;

    private List<Vector3> _vertices = new List<Vector3>();

    private List<int> _triangles = new List<int>();
    private List<Vector2> _uvs = new List<Vector2>();
    private List<Vector3> _normals = new List<Vector3>();

    //[SerializeField] private MeshFilter meshFilter;
    //[SerializeField] private MeshCollider meshCollider;

    private float terrainSurface = 0.5f;
    private int maxX = 32;
    private int maxZ;
    private int height = 32;
    private bool smoothTerrain = true;
    private bool flatShaded = true;

    private float[,,] terrainMap;

    public MarchCubesResult Run(float[,] input, int terrainMaxHeight)
    {
        height = terrainMaxHeight;
        maxX = input.GetLength(0) - 2;
        maxZ = input.GetLength(1) - 2;

        terrainMap = new float[maxX + 1, height + 1, maxZ + 1];

        PopulationTerrainMap(input);
        CreateMeshData();
        //BuildMesh();

        return new MarchCubesResult(_vertices, _uvs, _normals, _triangles);
    }

    private void Update()
    {
        //if (Keyboard.current.spaceKey.wasPressedThisFrame)
        //{
        //    _configIndex++;
        //    ClearMeshData();
        //    MarchCube(Vector3.zero, _configIndex);
        //    BuildMesh();
        //}
    }

    void CreateMeshData()
    {
        for (int x = 0; x < maxX; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < maxZ; z++)
                {
                    MarchCube(new Vector3I(x, y, z));
                }
            }
        }
    }


    void PopulationTerrainMap(float[,] input)
    {
        for (int x = 0; x < maxX + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < maxZ + 1; z++)
                {
                    float thisHeight = (float)height * input[x, z];
                    float point = 0f;

                    //if (y <= thisHeight - 0.5)
                    //{
                    //    point = 0;
                    //}
                    //else if (y > thisHeight - 0.5)
                    //{
                    //    point = 1;
                    //}
                    //else if (y > thisHeight)
                    //{
                    //    point = (float)y - thisHeight;
                    //}
                    //else
                    //{
                    //    point = thisHeight - point;
                    //}
//
                    terrainMap[x, y, z] = (float)y - thisHeight;
                }
            }
        }
    }


    void ClearMeshData()
    {
        _vertices.Clear();
        _triangles.Clear();
    }

    int VertForIndice(Vector3 vert, int bufferIndex)
    {
        for (int i = 0; i < _vertices.Count; i++)
        {
            if (vert == _vertices[i]) return i;
        }

        m_VertexBuffer[bufferIndex] = vert;
        //_vertices.Add(vert);
        _normals.Add(Vector3.Up);
        _uvs.Add(new Vector2(vert.X / (maxX - 1f), vert.Z / (maxZ - 1f)));
        ;
        return _vertices.Count + bufferIndex;
    }

    /*
    void BuildMesh()
    {
        Mesh mesh = new Mesh();
        mesh.vertices = _vertices.ToArray();
        mesh.triangles = _triangles.ToArray();
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }
    */

    int GetCubeConfiguration(float[] cube)
    {
        int configurationIndex = 0;

        for (int i = 0; i < 8; i++)
        {
            if (cube[i] > terrainSurface)
            {
                configurationIndex |= 1 << i;
            }
        }

        return configurationIndex;
    }

    float SampleTerrain(Vector3I point)
    {
        return terrainMap[point.X, point.Y, point.Z];
    }

    void MarchCube(Vector3I position)
    {
        float[] cube = new float[8];

        for (int i = 0; i < 8; i++)
        {
            cube[i] = SampleTerrain(position + Lookups.CornerTable[i]);
        }

        int configIndex = GetCubeConfiguration(cube);

        if (configIndex == 0 || configIndex == 255)
        {
            return;
        }

        int edgeIndex = 0;
        for (int i = 0; i < 5; i++)
        {
            var indexes = new int[3] { 0, 2, 1 };
            
            m_VertexBuffer[0] = Vector3.Zero;
            m_VertexBuffer[1] = Vector3.Zero;
            m_VertexBuffer[2] = Vector3.Zero;
            
            for (int p = 0; p < 3; p++)
            {
                int indice = Lookups.TriangleTable[configIndex, edgeIndex];

                if (indice == -1)
                {
                    return;
                }

                Vector3 vert1 = position + Lookups.CornerTable[Lookups.EdgeTable[indice, 0]];
                Vector3 vert2 = position + Lookups.CornerTable[Lookups.EdgeTable[indice, 1]];

                Vector3 vertPosition;
                if (smoothTerrain)
                {
                    float vert1Sample = cube[Lookups.EdgeTable[indice, 0]];
                    float vert2Sample = cube[Lookups.EdgeTable[indice, 1]];

                    float difference = vert2Sample - vert1Sample;

                    if (difference == 0)
                    {
                        difference = terrainSurface;
                    }
                    else
                    {
                        difference = (terrainSurface - vert1Sample) / difference;
                    }

                    vertPosition = vert1 + ((vert2 - vert1) * difference);
                }
                else
                {
                    vertPosition = (vert1 + vert2) / 2f;
                }

                if (flatShaded)
                {
                    m_VertexBuffer[p] = vertPosition;
                    //_vertices.Add(vertPosition);
                    _triangles.Add(_vertices.Count + p);
                    _normals.Add(Vector3.Up);
                    _uvs.Add(new Vector2(position.X / (maxX - 1f), position.Z / (maxZ - 1f)));
                }
                else
                {
                    _triangles.Add(VertForIndice(vertPosition, p));
                    //_normals.Add(Vector3.Up);
                    //_uvs.Add(new Vector2(position.X / (maxX - 1f), position.Z / (maxZ - 1f)));
                }
                

                edgeIndex++;
            }
            
            
            _vertices.Add(m_VertexBuffer[0]);
            _vertices.Add(m_VertexBuffer[2]);
            _vertices.Add(m_VertexBuffer[1]);
        }
    }
}