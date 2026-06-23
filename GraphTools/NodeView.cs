using System.Collections.Generic;
using System.Linq;
using Godot;
using psioniccloudgodot.GraphTools.Components;

namespace psioniccloudgodot.GraphTools;

public abstract partial class NodeView : GraphNode
{
    //private NodeContextMenu m_ContextMenu;

    private MarginContainer m_Padding;
    private VBoxContainer m_Layout;
    protected VBoxContainer m_Container;
    private bool m_IsDirty;

    public abstract string NodeTypeName { get; }

    public bool IsDirty => m_IsDirty;

    //public event Action<WorldGeneratorGraphNode> OnDeleteRequested;
    //public event Action<WorldGeneratorGraphNode> OnNodeUpdated;


    protected abstract void OnRefresh();

    //public bool HasDependencies => ConnectionSettings.Inputs.Any(x => x.HasConnection);

    //public bool HasDependants => ConnectionSettings.Outputs.Any(x => x.HasConnection);

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

    public void Refresh(bool force)
    {
        //var hasDependants = HasDependants;
        //var hasDependencies = HasDependencies;

        // The node is already clean (i.e. fully resolved).
        // So no need to do any more work.
        if (!m_IsDirty && !force) return;

        //RefreshDependencies(hasDependencies);
        //RefreshDependants(hasDependants);
    }

    private void RefreshDependencies(bool hasDependencies)
    {
        // Update this node.
        if (hasDependencies)
        {
            // Refresh dependencies first.
            // If their dependencies need refreshing, it should cascade.
            // Ideally until a node with node dependencies are found.
            // It should also hopefully mean extra work is cut down.
            // If a node can be resolved then it will only be done once and reused.
            // This is also purely for UI purposes.
            // The actual pipeline will be compiled into a deterministic set of operations.
            // This is so notes can update each other when there are changes in the ui.
            // In theory there should mostly be single changes so the traversal should be pretty simple.
            //foreach (var connection in ConnectionSettings.Inputs)
            //{
            //    if (connection.TryGetConnectionDetails(out var details))
            //    {
            //        details.Node.Refresh(false);
            //    }
            //}
        }

        OnRefresh();

        
        // Ordering is important.
        // This node should be marked as clean once the refresh is complete,
        // THEN tell dependants there is an update.
        // If not, it will cause a double op bug where the next node will update this one before this one completes it's refresh.
        //MarkAsClean();
    }
    
    private void RefreshDependants(bool hasDependants)
    {
        GD.Print("Refresh!");
        // Trigger a refresh in any dependants, so the changes should propagate throughout the graph.
        // This is a slight double operation.
        // This will refresh the next node, which will then check if this one is clean.
        //if (hasDependants)
        //{
        //    foreach (var connection in ConnectionSettings.Outputs)
        //    {
        //        if (connection.TryGetConnectionDetails(out var details))
        //        {
        //            // We force updates in dependants because they will be stale now.
        //            details.Node.Refresh(true);
        //        }
        //    }
        //}
    }
    
    protected void SetUp()
    {
        //CallDeferred(nameof(SetupPorts));

        CustomMinimumSize = new Vector2(200, 0);

        Title = DisplayName;

        InitializeConnections();

        // Add padding
        m_Padding = new MarginContainer();
        m_Padding.AddThemeConstantOverride("margin_left", 8);
        m_Padding.AddThemeConstantOverride("margin_right", 8);
        m_Padding.AddThemeConstantOverride("margin_top", 6);
        m_Padding.AddThemeConstantOverride("margin_bottom", 6);

        AddChild(m_Padding);

        // Add a layout inside the padding
        m_Layout = new VBoxContainer();

        m_Padding.AddChild(m_Layout);

        GD.Print("layout set");

        //InitializeControls(m_Layout);
    }

    private void OnFoldOutToggled(bool toggledOn)
    {
        m_Container.Visible = toggledOn;
    }

    protected abstract void InitializeControls(VBoxContainer layout);

    //protected abstract NodeConnections ConnectionSettings { get; }

    protected abstract string DisplayName { get; }

    protected abstract IEnumerable<NodeConnectionSlot> GetInputConnectionSlots();
    protected abstract IEnumerable<NodeConnectionSlot> GetOutputConnectionSlots();


    //protected abstract DataMap RequestDataMapFromOutputPort(int portIndex);
    
    //protected virtual NodeContextMenu BuildContextMenu() => m_ContextMenu = NodeContextMenu.Create();


    public void BuildNodeView(VBoxContainer layout)
    {
        InitializeControls(layout);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            // Right click pressed
            if (mouseEvent.ButtonIndex == MouseButton.Right && mouseEvent.Pressed)
            {
                // Show menu at mouse position (local to GraphEdit)
                //m_ContextMenu.Popup(new Rect2I((Vector2I)GetViewport().GetMousePosition(), Vector2I.Zero));
                AcceptEvent(); // Prevent event from propagating
            }
        }
    }

    public override void _Notification(int what)
    {
        if (what == NotificationParented && GetParent() is GraphEdit)
        {
            GD.Print("node parented");
            SetUp();
            //m_ContextMenu = BuildContextMenu();
            //m_ContextMenu.IdPressed += OnMenuItemSelected;
            //AddChild(m_ContextMenu);
        }
    }

    private void OnMenuItemSelected(long id)
    {
        /*
        // First check if the node is standard (like delete, clone etc.)
        switch ((StandardCommand)id)
        {
            case StandardCommand.Delete:
                GD.Print("Delete node selected");
                OnDeleteRequested?.Invoke(this);
                break;
            case StandardCommand.Duplicate:
                GD.Print("Duplicate node selected");
                break;
            case StandardCommand.Copy:
                break;
            case StandardCommand.Paste:
                break;
            case StandardCommand.Cut:
                break;
            case StandardCommand.SelectAll:
                break;
            case StandardCommand.Undo:
                break;
            case StandardCommand.Redo:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(id), id, null);
        }
        */
    }

    
    private void InitializeConnections()
    {
        var inputs = GetInputConnectionSlots().ToArray();
        var outputs = GetOutputConnectionSlots().ToArray();

        for (var i = 0; i < Mathf.Max(inputs.Length, outputs.Length); i++)
        {
            var input = i < inputs.Length ? inputs[i] : null;
            var output = i < outputs.Length ? outputs[i] : null;


            SetSlot(
                i,
                input is not null,
                input?.DataType.GetTypeId() ?? 0,
                input?.DataType.GetColor() ?? new Color(),
                output is not null,
                output?.DataType.GetTypeId() ?? 0,
                output?.DataType.GetColor() ?? new Color());

            //GD.Print($"{m_Layout is not null} {input?.Name} -> {output?.Name} {input?.DataType} -> {output?.DataType}");

            AddChild(NodeLabelSlot.Create(input?.Name ?? "", output?.Name ?? ""));
        }
        
    }
    
    
    /*
    public void ConnectInput(int portIndex, WorldGeneratorGraphNode node, int portIndexOnNode)
    {
        if (portIndex < 0 || portIndex >= ConnectionSettings.Inputs.Length)
            throw new ArgumentOutOfRangeException(nameof(portIndex), portIndex, null);

        var input = ConnectionSettings.Inputs[portIndex];
        if (input is null)
            throw new InvalidOperationException("Input slot is null");

        if (input.TryGetConnectionDetails(out var details))
        {
            GD.Print(
                $"Input {portIndex} already connected to {details.Node.DisplayName}:{details.ConnectedPortIndex}");
            return;
        }

        if (!input.Connect(node, portIndexOnNode))
        {
            GD.Print(
                $"Input {portIndex} already connected to {details.Node.DisplayName}:{details.ConnectedPortIndex}");
            return;
        }

        ConnectionSettings.Inputs[portIndex].Connect(node, portIndexOnNode);
//        GD.Print($"Connected {portIndex} -> {details.ConnectedNodeName}:{details.ConnectedPortIndex}");
    }
    */
    
    
    /*
    public void ConnectOutput(int portIndex, WorldGeneratorGraphNode node, int portIndexOnNode)
    {
        if (portIndex < 0 || portIndex >= ConnectionSettings.Outputs.Length)
            throw new ArgumentOutOfRangeException(nameof(portIndex), portIndex, null);

        var output = ConnectionSettings.Outputs[portIndex];
        if (output is null)
            throw new InvalidOperationException("Output slot is null");

        if (output.TryGetConnectionDetails(out var details))
        {
            GD.Print(
                $"Output {portIndex} already connected to {details.Node.DisplayName}:{details.ConnectedPortIndex}");
            return;
        }

        if (!output.Connect(node, portIndexOnNode))
        {
            GD.Print(
                $"Output {portIndex} already connected to {details.Node.DisplayName}:{details.ConnectedPortIndex}");
        }

        ConnectionSettings.Outputs[portIndex].Connect(node, portIndexOnNode);
    }
    */
    
    public void DisconnectOutput(int fromPort)
    {
        //if (fromPort < 0 || fromPort >= ConnectionSettings.Outputs.Length)
        //    throw new ArgumentOutOfRangeException(nameof(fromPort), fromPort, null);
//
        //var output = ConnectionSettings.Outputs[fromPort];
        //if (output is null)
        //    throw new InvalidOperationException("Output slot is null");
//
        //if (output.TryGetConnectionDetails(out var details))
        //{
        //    GD.Print($"Disconnected {details.Node.DisplayName}:{details.ConnectedPortIndex}");
        //}
//
        //output.ClearConnection();
    }

    public void DisconnectInput(int toPort)
    {
        //if (toPort < 0 || toPort >= ConnectionSettings.Inputs.Length)
        //    throw new ArgumentOutOfRangeException(nameof(toPort), toPort, null);
//
        //var input = ConnectionSettings.Inputs[toPort];
        //if (input is null)
        //    throw new InvalidOperationException("Input slot is null");
//
        //if (input.TryGetConnectionDetails(out var details))
        //{
        //    GD.Print($"Disconnected {details.Node.DisplayName}:{details.ConnectedPortIndex}");
        //}
//
        //input.ClearConnection();
    }

    /*
    public void TraverseBack(Dictionary<StringName, WorldGeneratorGraphNode> nodeMap)
    {
        //var isTerimal = true;
//
        //foreach (var input in ConnectionSettings.Inputs)
        //{
        //    if (input.TryGetConnectionDetails(out var details))
        //    {
        //        GD.Print($"Input {input.DisplayName} has connect");
        //        isTerimal = false;
        //        details.Node.TraverseBack(nodeMap);
        //    }
        //}
//
//
        //if (isTerimal)
        //{
        //    GD.Print("Is terminal.");
        //}
    }

    public void Update()
    {
        // This node has been updated. 
        // So triggered a refresh on the graph.
        //OnNodeUpdated?.Invoke(this);
    }

    public void MarkAsDirty() => m_IsDirty = true;

    public void MarkAsClean() => m_IsDirty = false;
    */


    /*
    public void TraverseForward(WorldGeneratorGraphTraversalContext context,
        Func<TraversalConnectionSlotFilterParameters, bool> connectionFilter)
    {
        if (!context.CanTraverseFurther) return;

        context.MarkNodeAsVisited(this);
        context.TickTraversal();

        foreach (var connectionSlot in ConnectionSettings.Outputs)
        {
            if (connectionFilter(new TraversalConnectionSlotFilterParameters(this, connectionSlot, context)))
            {
                if (connectionSlot.TryGetConnectionDetails(out var details))
                {
                    details.Node.TraverseForward(context, connectionFilter);
                }
            }
        }
    }
    */
    
    /*
    public void TraverseBackwards(WorldGeneratorGraphTraversalContext context,
        Func<TraversalConnectionSlotFilterParameters, bool> connectionFilter)
    {
        if (!context.CanTraverseFurther) return;

        context.MarkNodeAsVisited(this);
        context.TickTraversal();

        foreach (var connectionSlot in ConnectionSettings.Outputs)
        {
            if (connectionFilter(new TraversalConnectionSlotFilterParameters(this, connectionSlot, context)))
            {
                if (connectionSlot.TryGetConnectionDetails(out var details))
                {
                    details.Node.TraverseForward(context, connectionFilter);
                }
            }
        }
    }
    */

    /*
    public void TraverseForwardByPort(int portIndex)
    {
        foreach (var output in ConnectionSettings.Outputs)
        {
            // Trigger an update in these.
            // This should be clean because the graph doesn't allow cycles. 
            // However, because this is recursive, we need to make sure we don't trigger an infinite loop.
        }


        // First get the port details.
        //if (!ConnectionSettings.TryGetInputPort(portIndex, out var inputPort))
        //    {
        // Port doesn't exist.
        //        return;
        //    }
    }
    */


    /*
    public bool TryGetDataForPort(int portIndex, out DataMap data)
    {
        if (portIndex < 0 || portIndex >= ConnectionSettings.Outputs.Length)
        {
            data = null;
            return false;
        }
        
        var output = ConnectionSettings.Outputs[portIndex];

        if (!output.HasConnection)
        {
            data = null;
            return false;
        }
        
        // Get the data.

        data = RequestDataMapFromOutputPort(portIndex);
        return true;
    }
    */
}