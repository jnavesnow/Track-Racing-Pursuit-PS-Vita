using System;

namespace InfiniteTerrain.Libs
{
	public static class SimplexNoise
	{
		private static readonly int[][] grad3;

		private static int[] p;

		private static readonly int[] perm;

		static SimplexNoise()
		{
			grad3 = new int[12][]
			{
				new int[3] { 1, 1, 0 },
				new int[3] { -1, 1, 0 },
				new int[3] { 1, -1, 0 },
				new int[3] { -1, -1, 0 },
				new int[3] { 1, 0, 1 },
				new int[3] { -1, 0, 1 },
				new int[3] { 1, 0, -1 },
				new int[3] { -1, 0, -1 },
				new int[3] { 0, 1, 1 },
				new int[3] { 0, -1, 1 },
				new int[3] { 0, 1, -1 },
				new int[3] { 0, -1, -1 }
			};
			p = new int[256]
			{
				151, 160, 137, 91, 90, 15, 131, 13, 201, 95,
				96, 53, 194, 233, 7, 225, 140, 36, 103, 30,
				69, 142, 8, 99, 37, 240, 21, 10, 23, 190,
				6, 148, 247, 120, 234, 75, 0, 26, 197, 62,
				94, 252, 219, 203, 117, 35, 11, 32, 57, 177,
				33, 88, 237, 149, 56, 87, 174, 20, 125, 136,
				171, 168, 68, 175, 74, 165, 71, 134, 139, 48,
				27, 166, 77, 146, 158, 231, 83, 111, 229, 122,
				60, 211, 133, 230, 220, 105, 92, 41, 55, 46,
				245, 40, 244, 102, 143, 54, 65, 25, 63, 161,
				1, 216, 80, 73, 209, 76, 132, 187, 208, 89,
				18, 169, 200, 196, 135, 130, 116, 188, 159, 86,
				164, 100, 109, 198, 173, 186, 3, 64, 52, 217,
				226, 250, 124, 123, 5, 202, 38, 147, 118, 126,
				255, 82, 85, 212, 207, 206, 59, 227, 47, 16,
				58, 17, 182, 189, 28, 42, 223, 183, 170, 213,
				119, 248, 152, 2, 44, 154, 163, 70, 221, 153,
				101, 155, 167, 43, 172, 9, 129, 22, 39, 253,
				19, 98, 108, 110, 79, 113, 224, 232, 178, 185,
				112, 104, 218, 246, 97, 228, 251, 34, 242, 193,
				238, 210, 144, 12, 191, 179, 162, 241, 81, 51,
				145, 235, 249, 14, 239, 107, 49, 192, 214, 31,
				181, 199, 106, 157, 184, 84, 204, 176, 115, 121,
				50, 45, 127, 4, 150, 254, 138, 236, 205, 93,
				222, 114, 67, 29, 24, 72, 243, 141, 128, 195,
				78, 66, 215, 61, 156, 180
			};
			perm = new int[512];
			for (int i = 0; i < 512; i++)
			{
				perm[i] = p[i & 0xFF];
			}
		}

		private static int fastfloor(float x)
		{
			if (!(x > 0f))
			{
				return (int)x - 1;
			}
			return (int)x;
		}

		private static float dot(int[] g, float x, float y)
		{
			return (float)g[0] * x + (float)g[1] * y;
		}

		private static float dot(int[] g, float x, float y, float z)
		{
			return (float)g[0] * x + (float)g[1] * y + (float)g[2] * z;
		}

		private static float dot(int[] g, float x, float y, float z, float w)
		{
			return (float)g[0] * x + (float)g[1] * y + (float)g[2] * z + (float)g[3] * w;
		}

		public static float Noise(float xin, float yin)
		{
			float num = (float)(0.5 * (Math.Sqrt(3.0) - 1.0));
			float num2 = (xin + yin) * num;
			int num3 = fastfloor(xin + num2);
			int num4 = fastfloor(yin + num2);
			float num5 = (float)((3.0 - Math.Sqrt(3.0)) / 6.0);
			float num6 = (float)(num3 + num4) * num5;
			float num7 = (float)num3 - num6;
			float num8 = (float)num4 - num6;
			float num9 = xin - num7;
			float num10 = yin - num8;
			int num11;
			int num12;
			if (num9 > num10)
			{
				num11 = 1;
				num12 = 0;
			}
			else
			{
				num11 = 0;
				num12 = 1;
			}
			float num13 = num9 - (float)num11 + num5;
			float num14 = num10 - (float)num12 + num5;
			float num15 = num9 - 1f + 2f * num5;
			float num16 = num10 - 1f + 2f * num5;
			int num17 = num3 & 0xFF;
			int num18 = num4 & 0xFF;
			int num19 = perm[num17 + perm[num18]] % 12;
			int num20 = perm[num17 + num11 + perm[num18 + num12]] % 12;
			int num21 = perm[num17 + 1 + perm[num18 + 1]] % 12;
			float num22 = 0.5f - num9 * num9 - num10 * num10;
			float num23;
			if (num22 < 0f)
			{
				num23 = 0f;
			}
			else
			{
				num22 *= num22;
				num23 = num22 * num22 * dot(grad3[num19], num9, num10);
			}
			float num24 = 0.5f - num13 * num13 - num14 * num14;
			float num25;
			if (num24 < 0f)
			{
				num25 = 0f;
			}
			else
			{
				num24 *= num24;
				num25 = num24 * num24 * dot(grad3[num20], num13, num14);
			}
			float num26 = 0.5f - num15 * num15 - num16 * num16;
			float num27;
			if (num26 < 0f)
			{
				num27 = 0f;
			}
			else
			{
				num26 *= num26;
				num27 = num26 * num26 * dot(grad3[num21], num15, num16);
			}
			return 70f * (num23 + num25 + num27);
		}
	}
}
