public class BSPEdge
{
	public int vert1;

	public int vert2;

	public BSPEdge(ushort vert1, ushort vert2)
	{
		this.vert1 = vert1;
		this.vert2 = vert2;
	}

	public override string ToString()
	{
		return "Vert1: " + vert1 + " Vert2: " + vert2 + "\r\n";
	}
}
