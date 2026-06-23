using System;
using Godot;
using psioniccloudgodot.GraphTools;

namespace psioniccloudgodot.addons.tests.scripts;

[Tool]
[GlobalClass]
public partial class TestGraphView : GraphView
{
    protected override string GetStorePath()
    {
        return ".psitools/test";
    }

    protected override void OnReady()
    {
        AddNode<TestNodeView>(new Vector2(100, 100));
        AddNode<TestNodeView>(new Vector2(200, 200));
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
            { } type when t == typeof(TestNodeView) => new TestNodeView(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    protected override NodeView CreateNode(string nodeTypeName, StringName id, Vector2 position)
    {
        throw new NotImplementedException();
    }
}