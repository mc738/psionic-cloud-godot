using Godot;

namespace psioniccloudgodot.GraphTools;

public interface IGraphDataType
{
    Color GetColor();

    int GetTypeId();
}