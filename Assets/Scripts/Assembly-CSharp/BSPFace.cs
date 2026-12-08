public class BSPFace
{
	public ushort plane_id;

	public ushort side;

	public uint firstEdgeIndex;

	public ushort numberEdges;

	public ushort texinfo_id;

	public byte[] Styles;

	public uint lightmapOffset;

	public BSPFace(ushort PlaneID, ushort Side, uint firstEdge, ushort NumberEdges, ushort texInfoID, byte[] Styles, uint LightMapOffSet, int offset)
	{
		plane_id = PlaneID;
		side = Side;
		firstEdgeIndex = firstEdge;
		numberEdges = NumberEdges;
		texinfo_id = texInfoID;
		this.Styles = Styles;
		lightmapOffset = LightMapOffSet;
		if (LightMapOffSet > offset)
		{
			lightmapOffset = 0u;
		}
	}

	public BSPFace()
	{
	}

	public override string ToString()
	{
		return "EdgeListIndex: " + firstEdgeIndex + " NumEdges: " + numberEdges + " TexinfoIndex: " + texinfo_id + "\r\n";
	}
}
