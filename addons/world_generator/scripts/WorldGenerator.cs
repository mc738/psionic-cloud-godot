using System.Collections.Generic;
using Godot;
using psioniccloudgodot.addons.tests.scripts;
using psioniccloudgodot.addons.world_generator.scripts.Components;
using psioniccloudgodot.addons.world_generator.scripts.Components.ContextMenus;
using psioniccloudgodot.addons.world_generator.scripts.Components.Nodes;
using psioniccloudgodot.GraphTools;
using psioniccloudgodot.MatchingCubes;

namespace psioniccloudgodot.addons.world_generator.scripts;

[Tool]
[GlobalClass]
public partial class WorldGenerator : Control
{
    private WorldGeneratorGraphContextMenu m_ContextMenu;
    private WorldGeneratorGraphView m_GraphView;
    private Vector2 m_MousePosition;
    private GraphSidePanel m_SidePanel;
    private PreviewViewPort m_PreviewViewPort;


    public override void _EnterTree()
    {
        base._EnterTree();
        GD.Print("Enter tree");
        //GetNode<WorldGeneratorGraphView>()
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        m_ContextMenu = new WorldGeneratorGraphContextMenu();
        AddChild(m_ContextMenu);

        m_GraphView = GetNode<WorldGeneratorGraphView>("TabContainer/GraphView/Graph");
        m_SidePanel = GetNode<GraphSidePanel>("TabContainer/GraphView/SidePanel");
        m_PreviewViewPort = GetNode<PreviewViewPort>("TabContainer/Preview/PreviewViewport");

        m_ContextMenu.OnAddNodeRequested += (node) =>
            m_GraphView.AddNode<NoiseGeneratorNode>(m_MousePosition);

        m_ContextMenu.GeneratePreviewRequested += GeneratePreviewMesh;

        //CallDeferred(nameof(Test));

        //m_GraphView.AddNode<NoiseGeneratorNode>(new Vector2(100, 100));

        var menu = new MenuBar();

        var filePopup = new PopupMenu();

        filePopup.Title = "File";

        filePopup.AddItem("New", 1);
        filePopup.AddItem("Load", 1);
        filePopup.AddItem("Save", 1);

        menu.AddChild(filePopup);

        AddChild(menu);
    }

    private void Test()
    {
        //m_GraphView.AddNode<NoiseGeneratorNode>(new Vector2(100, 100));
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public void ShowContextMenu()
    {
        GD.Print("Show context menu");
        m_MousePosition = GetViewport().GetMousePosition();

        m_ContextMenu.Popup(new Rect2I((Vector2I)m_MousePosition, Vector2I.Zero));
    }

    public void GraphNodeSelected(Node node)
    {
        if (node is not NodeView view) return;

        GD.Print(view.NodeTypeName);
        m_SidePanel.ShowNodeDetails(view);
    }

    public void GraphNodeDeselected(Node node)
    {
        if (node is not NodeView view) return;

        m_SidePanel.ClearNodeDetails();
    }


    public void GeneratePreviewMesh()
    {
        Godot.Collections.Array surfaceArray = [];
        surfaceArray.Resize((int)Mesh.ArrayType.Max);

        // C# arrays cannot be resized or expanded, so use Lists to create geometry.
        List<Vector3> verts = [];
        List<Vector2> uvs = [];
        List<Vector3> normals = [];
        List<int> indices = [];

        /***********************************
         * Insert code here to generate mesh.
         * *********************************/

        var noiseGenerator = new PsiTools.FastNoiseLite();
        var map = new float[128, 128];

        for (int x = 0; x < 128; x++)
        {
            for (int y = 0; y < 128; y++)
            {
                float v = noiseGenerator.GetNoise(x, y);

                // Normalize from [-1,1] → [0,1]
                float n = (v + 1f) * 0.5f;

                // Clamp just in case
                n = Mathf.Clamp(n, 0f, 1f);


                map[x, y] = n;
            }
        }

        var result = new Marching().Run(map, 30);
        
        GD.Print(result.Verts.Count);
        GD.Print(result.Normals.Count);

        // Convert Lists to arrays and assign to surface array
        surfaceArray[(int)Mesh.ArrayType.Vertex] = result.Verts.ToArray();
        //surfaceArray[(int)Mesh.ArrayType.TexUV] = result.Uvs.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Normal] = result.Normals.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Index] = result.Indices.ToArray();

        var arrMesh = new ArrayMesh();

        arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);

        m_PreviewViewPort.SetMesh(arrMesh);
        
        ResourceSaver.Save(arrMesh,"res://my_mesh.tres");
    }
}