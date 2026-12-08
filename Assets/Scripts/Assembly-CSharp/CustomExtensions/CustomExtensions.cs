using System.IO;
using System.Text;
using UnityEngine;

namespace CustomExtensions
{
	public static class CustomExtensions
	{
		public static Point3s ReadPoint3s(this BinaryReader BinRead)
		{
			return new Point3s(BinRead.ReadInt16(), BinRead.ReadInt16(), BinRead.ReadInt16());
		}

		public static Vector3 ReadVector3(this BinaryReader BinRead)
		{
			return new Vector3(BinRead.ReadSingle(), BinRead.ReadSingle(), BinRead.ReadSingle());
		}

		public static int[] ReadInt32Array(this BinaryReader BinRead, int Count)
		{
			int[] array = new int[Count];
			for (int i = 0; i < Count; i++)
			{
				array[i] = BinRead.ReadInt32();
			}
			return array;
		}

		public static string LoadCleanString(this BinaryReader BinRead, int Count)
		{
			byte[] array = BinRead.ReadBytes(Count);
			if (array == null)
			{
				return null;
			}
			bool flag = false;
			char[] chars = Encoding.UTF8.GetChars(array);
			for (int i = 0; i < chars.Length; i++)
			{
				if (char.IsControl(chars[i]) || flag)
				{
					chars[i] = '\0';
					flag = true;
				}
			}
			return new string(chars);
		}

		public static uint[] ReadUInt32Array(this BinaryReader BinRead, int Count)
		{
			uint[] array = new uint[Count];
			for (int i = 0; i < Count; i++)
			{
				array[i] = BinRead.ReadUInt32();
			}
			return array;
		}

		public static Vector3 ReadBBoxshort(this BinaryReader BinRead)
		{
			return new Vector3(BinRead.ReadInt16(), BinRead.ReadInt16(), BinRead.ReadInt16());
		}
	}
}
