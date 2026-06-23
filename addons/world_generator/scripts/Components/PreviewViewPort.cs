using Godot;

namespace psioniccloudgodot.addons.world_generator.scripts.Components;

[Tool]
[GlobalClass]
public partial class PreviewViewPort : SubViewportContainer
{
    private Camera3D m_Camera;
    private SubViewport m_SubViewport;

    public override void _Ready()
    {
        m_SubViewport = GetNode<SubViewport>("SubViewport");
        m_Camera = GetNode<Camera3D>("SubViewport/Preview/PreviewCamera");

        MouseFilter = MouseFilterEnum.Stop;
        m_SubViewport.SetDisableInput(false);
    }
    
    public override void _Input(InputEvent e)
    {
        if (e is InputEventMouseMotion motion && Input.IsMouseButtonPressed(MouseButton.Right))
        {
            m_Camera.RotateY(-motion.Relative.X * 0.01f);
            m_Camera.RotateX(-motion.Relative.Y * 0.01f);
        }

        if (e is InputEventKey key)
        {
            GD.Print("GOOOO");
            if (key.Keycode == Key.X)
            {
                m_Camera.Translate(Vector3.Right * 0.5f);
            }
            else if (key.Keycode == Key.Z)
            {
                m_Camera.Translate(Vector3.Left * 0.5f);
            }
        }
    }
    
    private void FocusCameraOnMesh(MeshInstance3D mesh)
    {
        var aabb = mesh.GetAabb();
        var center = aabb.GetCenter();
        var radius = aabb.Size.Length() * 0.5f;

        m_Camera.Position = center + new Vector3(0, radius * 0.5f, radius * 2f);
        m_Camera.LookAt(center);
    }

    public void SetMesh(Mesh mesh)
    {
        foreach (var child in GetChildren())
        {
            if (child is MeshInstance3D meshInstance)
                child.QueueFree();
        }
        
        var instance = new MeshInstance3D() { Mesh = mesh };
        AddChild(instance);
        FocusCameraOnMesh(instance);
    }
    
    
}