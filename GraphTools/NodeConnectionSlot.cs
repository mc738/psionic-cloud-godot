namespace psioniccloudgodot.GraphTools;

public class NodeConnectionSlot(int port, string name, IGraphDataType dataType)
{
    public int Port { get; private set; } = port;
    public string Name { get; private set; } = name;
    public IGraphDataType DataType { get; private set; } = dataType;
}