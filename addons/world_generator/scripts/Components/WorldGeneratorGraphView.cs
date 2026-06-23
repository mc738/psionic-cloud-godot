using System;
using Godot;
using psioniccloudgodot.addons.world_generator.scripts.Components.Nodes;
using psioniccloudgodot.GraphTools;

namespace psioniccloudgodot.addons.world_generator.scripts.Components;

[Tool]
[GlobalClass]
public partial class WorldGeneratorGraphView : GraphView
{
    protected override string GetStorePath()
    {
        return ".psitools/world_generator";
    }

    protected override void OnReady()
    {
    }

    protected override bool TestConnectionValidity(StringName fromNode, int fromPort, StringName toNode, int toPort)
    {
        return true;
    }

    protected override NodeView CreateNode<TNode>(StringName id, Vector2 position)
    {
        var t = typeof(TNode);

        return t switch
        {
            { } type when t == typeof(NoiseGeneratorNode) => new NoiseGeneratorNode(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    protected override NodeView CreateNode(string nodeTypeName, StringName id, Vector2 position)
    {
        switch (nodeTypeName)
        {
            case "noise_generator":
                return CreateNode<NoiseGeneratorNode>(id, position);
            default:
                throw new ArgumentOutOfRangeException(nameof(nodeTypeName), nodeTypeName, null);
        }
    }
}