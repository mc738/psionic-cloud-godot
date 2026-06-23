using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Godot;
using Microsoft.FSharp.Core;
using PsiStore;

namespace psioniccloudgodot.GraphTools;

public abstract partial class GraphView : GraphEdit
{
    private Dictionary<StringName, NodeView> m_Nodes = new();
    
    //private Dictionary<StringName, WorldGeneratorGraphNode> m_Nodes = new();
    //private WorldGeneratorOutputNode m_Output;
    private PsiStore.PsiStoreContext m_Store;
    
    [Signal] public delegate void ShowContextMenuEventHandler();
    
    public override void _EnterTree()
    {
        if (Engine.IsEditorHint())
            ClearGraph();

        if (OS.HasFeature("editor"))
            GD.Print("Rebuild.");
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        if (OS.HasFeature("editor"))
            GD.Print("Rebuild - ready.");
        
        var pluginDirectory = ".psitools/world_generator";

        var path = GetStorePath();

        Directory.CreateDirectory(GetStorePath());

        m_Store = PsiStoreContext.Create(Path.Join(GetStorePath(), "store.db"),
            FSharpOption<JsonSerializerOptions>.None);

        // Load the context from the store.

        // 

        if (!m_Store.GetFlag("initialized"))
        {
            GD.Print("Store not initialized. Initializing store.");
            InitializeStore();
        }
        else
        {
            GD.Print("Store initialized, skipping");
        }
        
        BuildGraph();

        //AddChild(m_ContextMenu);

        //m_ContextMenu.OnAddNodeRequested += OnAddNodeRequested;
        //m_ContextMenu.TraversalRequested += TraversalRequested;

        // Connect menu selection signal
        //m_ContextMenu.IdPressed += OnMenuItemSelected;

        // GODOT is weird and apparently DisconnectRequested needs to be linked up here.
        DisconnectionRequest += ((node, port, toNode, toPort) =>
        {
            OnDisconnectionRequest(node, (int)port, toNode, (int)toPort);
        });
        
        OnReady();
    }

    protected abstract string GetStorePath();
    
    protected abstract void OnReady();
    
    private void BuildGraph()
    {
        foreach (var nodeData in m_Store.GetNodesForGraph("main"))
        {
            // TODO add option or error handling.
            var node = CreateNode(nodeData.NodeType, nodeData.Id, new Vector2((float)nodeData.PositionX, (float)nodeData.PositionY));
            
            AddNodeToGraph(node, nodeData.Id, new Vector2((float)nodeData.PositionX, (float)nodeData.PositionY));
        }

        foreach (var nodeConnection in m_Store.GetNodeConnectionsForGraph("main"))
        {
            ConnectNode(
                nodeConnection.FromNodeId, 
                (int)nodeConnection.FromNodePort, 
                nodeConnection.ToNodeId,
                (int)nodeConnection.ToNodePort);
        }
    }

    private void InitializeStore()
    {
        m_Store.CreateGraph("main", "Main");

        m_Store.SetFlag("initialized", true);
    }

    /// <summary>
    /// Internal method to clear the graph.
    /// This will not remove any nodes from the backing store.
    /// </summary>
    private void ClearGraph()
    {
        GD.Print("Clearing graph");
        foreach (var d in GetConnectionList())
        {
            DisconnectNode(
                (StringName)d["from_node"],
                (int)d["from_port"],
                (StringName)d["to_node"],
                (int)d["to_port"]
            );
        }

        // Remove all nodes

        foreach (var node in m_Nodes.Values)
        {
            //GD.Print("Hello, World!");
            node.QueueFree();
        }

        m_Nodes.Clear();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            // Right click pressed
            if (mouseEvent.ButtonIndex == MouseButton.Right && mouseEvent.Pressed)
            {
                GD.Print("Right click");
                // Show menu at mouse position (local to GraphEdit)
                var r = EmitSignal(SignalName.ShowContextMenu);
                //GD.PrintErr(r);
                //m_ContextMenu.Popup(new Rect2I((Vector2I)GetViewport().GetMousePosition(), Vector2I.Zero));
                AcceptEvent(); // Prevent event from propagating
            }
        }
    }

    private void OnMenuItemSelected(long id)
    {
        switch (id)
        {
            case 0:
                GD.Print("Add Node clicked");
                break;
            case 1:
                GD.Print("Delete Node clicked");
                break;
            case 2:
                GD.Print("Clear All clicked");
                break;
        }
    }
    
    public void OnConnectionRequest(StringName fromNode, int fromPort, StringName toNode, int toPort)
    {
        GD.Print($"Connection Requested - {fromNode} {fromPort} -> {toNode} {toPort}");

        // TODO test if valid.
        TestConnectionValidity(fromNode, fromPort, toNode, toPort);

        foreach (var connection in GetConnectionList())
        {
            var existingToNode = (StringName)connection["to_node"];
            var existingToPort = (int)connection["to_port"];

            if (existingToNode == toNode && existingToPort == toPort)
                return;
        }


        // Connection is ok.
        //m_Nodes[fromNode].ConnectOutput(fromPort, m_Nodes[toNode], toPort);
        //m_Nodes[toNode].ConnectInput(toPort, m_Nodes[fromNode], fromPort);

        ConnectNode(fromNode, fromPort, toNode, toPort);

        m_Store.AddNodeConnection(fromNode, fromPort, toNode, toPort);
        
        // TODO this will need to be repeated.
        //m_Nodes[toNode].MarkAsDirty();
        //m_Nodes[fromNode].MarkAsDirty();

        //m_Nodes[toNode].Refresh(true);
        Refresh();
    }
    
    protected abstract bool TestConnectionValidity(StringName fromNode, int fromPort, StringName toNode, int toPort);

    private void OnDisconnectionRequest(StringName fromNode, int fromPort, StringName toNode, int toPort)
    {
        GD.Print($"Disconnection Requested - {fromNode} {fromPort} -> {toNode} {toPort}");
        DisconnectNode(fromNode, fromPort, toNode, toPort);

        // m_Nodes[fromNode].DisconnectOutput(fromPort);
        //m_Nodes[toNode].DisconnectInput(toPort);

        m_Store.DeleteNodeConnection(fromNode, fromPort, toNode, toPort);
        
        // TODO this will need to be repeated.
        //m_Nodes[toNode].MarkAsDirty();
        //m_Nodes[fromNode].MarkAsDirty();

        m_Nodes[toNode].Refresh(true);
    }

    public void AddNode<TNode>(Vector2 position) where TNode : NodeView
    {
        var nodeId = Guid.NewGuid().ToString("n");

        var node = CreateNode<TNode>(nodeId, position);
        
        m_Store.CreateNode(nodeId, "main", node.NodeTypeName, "", 100, 100);
        
        AddNodeToGraph(node, nodeId, position); 
    }
    
    // Derived types should implement this to add a node to the graph.
    // It is up to them how to create the NodeView object, any initialization etc.
    protected abstract NodeView CreateNode<TNode>(StringName id, Vector2 position) where TNode : NodeView;
    
    // Derived types should implement this to add a node to the graph.
    // It is up to them how to create the NodeView object, any initialization etc.
    // This version is none generic and uses a nodeType
    protected abstract NodeView CreateNode(string nodeTypeName, StringName id, Vector2 position);
    
    
    
    /// <summary>
    /// Add a node to the graph, this will not add it to any backing store.
    /// </summary>
    /// <param name="nodeType"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private void AddNodeToGraph(NodeView node, StringName id, Vector2 position)
    {
        //WorldGeneratorGraphNode node;
//
        //switch (nodeType)
        //{
        //    case XmlParser.NodeType.Input:
        //        node = new WorldGeneratorInputNode();
        //        break;
        //    case XmlParser.NodeType.Output:
        //        node = new WorldGeneratorOutputNode();
        //        break;
        //    case XmlParser.NodeType.NoiseGenerator:
        //        node = new WorldGeneratorNoiseGenerator();
        //        break;
        //    case XmlParser.NodeType.RegionGenerator:
        //        node = new RegionsGeneratorNode();
        //        break;
        //    case XmlParser.NodeType.ToMaskConverter:
        //        node = new ToMaskConverterNode();
        //        break;
        //    case XmlParser.NodeType.Add:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //        break;
        //    case XmlParser.NodeType.Subtract:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //        break;
        //    case XmlParser.NodeType.Multiply:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //        break;
        //    case XmlParser.NodeType.Divide:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //        break;
        //    case XmlParser.NodeType.CombineData:
        //        node = new CombineDataNode();
        //        break;
        //    case XmlParser.NodeType.Constant:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //        break;
        //    default:
        //        throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, null);
        //}
//
        node.Name = id;
        
            m_Nodes.Add(node.Name, node);
//
        //node.OnDeleteRequested += Node_OnDeleteRequested;
        //node.OnNodeUpdated += Node_OnNodeUpdated;
//
        GD.Print($"Added {node.Name}");
        AddChild(node);
        node.PositionOffset = position;
    }

    //private void Node_OnNodeUpdated(WorldGeneratorGraphNode node)
    //{
    //    // Handle updating the graph, we assume only inputs will change
//
//
    //    node.Refresh(false);
    //}

    //private void Node_OnDeleteRequested(WorldGeneratorGraphNode node)
    //{
    //    DeleteNode(node.Name);
    //}

    public override void _Input(InputEvent e)
    {
        if (e.IsActionPressed("ui_text_delete"))
        {
            var node = GetSelectedNode();
            if (node != null)
                DeleteNode(node.Name);

            AcceptEvent();
        }
    }

    public void DeleteNode(StringName nodeName)
    {
        if (!(m_Nodes.TryGetValue(nodeName, out var node)))
        {
            GD.Print($"Node '{nodeName}' not found");
            return;
        }

        // Step 1: Disconnect all connections involving this node
        DisconnectAllForNode(nodeName);

        m_Store.DeleteNode(nodeName);
        m_Nodes.Remove(nodeName);
        
        // Clear up the node.
        //node.OnDeleteRequested -= Node_OnDeleteRequested;

        // Step 2: Remove the node from the graph
        node.QueueFree();
    }

    public GraphNode GetSelectedNode()
    {
        foreach (var child in GetChildren())
        {
            if (child is NodeView node && node.Selected)
                return node;
        }

        return null;
    }

    private void DisconnectAllForNode(StringName node)
    {
        foreach (var connections in GetConnectionList())
        {
            // TODO move to utils.
            var fromNode = (StringName)connections["from_node"];
            var fromPort = (int)connections["from_port"];
            var toNode = (StringName)connections["to_node"];
            var toPort = (int)connections["to_port"];

            if (fromNode == node || toNode == node)
            {
                DisconnectNode(fromNode, fromPort, toNode, toPort);
                m_Nodes[fromNode].DisconnectOutput(fromPort);
                m_Nodes[toNode].DisconnectInput(toPort);
            }
        }
    }

    // Refresh the full graph.
    public void Refresh()
    {
    }
}