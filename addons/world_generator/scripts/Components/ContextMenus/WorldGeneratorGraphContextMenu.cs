using System;
using Godot;

namespace psioniccloudgodot.addons.world_generator.scripts.Components.ContextMenus;

public partial class WorldGeneratorGraphContextMenu : PopupMenu
{
    
    //public event Action<XmlParser.NodeType> OnAddNodeRequested;
    
    public event Action TraversalRequested;

    public event Action<string> OnAddNodeRequested;
    
    public event Action GeneratePreviewRequested;
    
    public override void _Ready()
    {

        AddItem("Add node", 1);
        AddItem("Generate preview", 2);
        AddItem("Traverse", Int32.MaxValue);
        //
        //AddItem("Save");
//
        //AddItem("Clear All", 2);
        //AddSeparator();
//
        IdPressed += ItemSelected;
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

        if (id == 1)
        {
            GD.Print("Add noise node");
            OnAddNodeRequested?.Invoke("noise_generator");
        }
        
        
        if (id == 2)
        {
            GD.Print("Generate preview");
            GeneratePreviewRequested?.Invoke();
        }
    }

    private void Child_OnAddNodeRequested(XmlParser.NodeType node)
    {
        //OnAddNodeRequested?.Invoke(node);
    }
}