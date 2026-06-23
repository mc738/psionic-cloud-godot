using Godot;

namespace psioniccloudgodot.GraphTools.Components;

public partial class NodeLabelSlot : HBoxContainer
{
    public static NodeLabelSlot Create(string leftLabel, string rightLabel)
    {
        var slot = new NodeLabelSlot();

        var left =
            new Label()
            {
                Text = leftLabel, HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

        var right =
            new Label()
            {
                Text = rightLabel, HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };


        left.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        right.SizeFlagsHorizontal = SizeFlags.ExpandFill;

        slot.AddChild(left);
        slot.AddChild(right);

        return slot;
    }
}