using System;
using Godot;

namespace psioniccloudgodot.GraphTools;

public partial class GraphContextMenu : PopupMenu
{
    //public event Action<XmlParser.NodeType> OnAddNodeRequested;
    
    public event Action TraversalRequested;
    
    public override void _Ready()
    {

        AddItem("Traverse", Int32.MaxValue);
        //
        //AddItem("Save");
//
        //AddItem("Clear All", 2);
        //AddSeparator();
//
        //IdPressed += ItemSelected;
        //
        //var addMenu = new AddNodeSubMenu();
        //
        //addMenu.OnAddNodeRequested += Child_OnAddNodeRequested;
        //
        //AddSubmenuNodeItem("Add Node", addMenu);
        
    }

    private void ItemSelected(long id)
    {
        if (id == Int32.MaxValue)
        {
            GD.Print("Traversal required");
            TraversalRequested?.Invoke();
        }
    }

    private void Child_OnAddNodeRequested(XmlParser.NodeType node)
    {
        //OnAddNodeRequested?.Invoke(node);
    }
}