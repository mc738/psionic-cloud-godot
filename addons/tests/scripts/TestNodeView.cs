using System.Collections.Generic;
using Godot;
using psioniccloudgodot.GraphTools;

namespace psioniccloudgodot.addons.tests.scripts;

[Tool]
[GlobalClass]
public partial class TestNodeView : NodeView
{
    public override string NodeTypeName => "test";

    protected override void OnRefresh()
    {
        
    }

    protected override void InitializeControls(VBoxContainer layout)
    {
        
    }

    protected override string DisplayName => "Test Node";
    protected override IEnumerable<NodeConnectionSlot> GetInputConnectionSlots() =>
    [
        new NodeConnectionSlot(0, "Input 1", new TestDataType1()),
        new NodeConnectionSlot(1, "Input 2", new TestDataType2())
    ];

    protected override IEnumerable<NodeConnectionSlot> GetOutputConnectionSlots() =>
    [
        new NodeConnectionSlot(0, "Output 1", new TestDataType1()),
        new NodeConnectionSlot(1, "Output 2", new TestDataType2())
    ];
}

public class TestDataType1 :IGraphDataType
{
    public Color GetColor()
    {
        return new Color(1, 0, 0, 1);
    }

    public int GetTypeId()
    {
        return 1;
    }
}


public class TestDataType2 :IGraphDataType
{
    public Color GetColor()
    {
        return new Color(0, 1, 0, 1);
    }

    public int GetTypeId()
    {
        return 2;
    }
}