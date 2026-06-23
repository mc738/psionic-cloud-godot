using System.Collections.Generic;
using Godot;

namespace psioniccloudgodot.MatchingCubes;

public class MarchCubesResult
{
    public List<Vector3> Verts { get; private set; }
    public List<Vector2> Uvs { get; private set; }
    public List<Vector3> Normals { get; private set; }
    public List<int> Indices { get; private set; }

    public MarchCubesResult(List<Vector3> verts, List<Vector2> uvs, List<Vector3> normals, List<int> indices)
    {
        Verts = verts;
        Uvs = uvs;
        Normals = normals;
        Indices = indices;
    }
}