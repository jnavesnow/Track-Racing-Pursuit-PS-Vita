using System;
using UnityEngine;

[Serializable]
public class VertexColour
{
	public Color top_left = Color.white;

	public Color top_right = Color.white;

	public Color bottom_right = Color.white;

	public Color bottom_left = Color.white;

	public VertexColour()
	{
	}

	public VertexColour(Color init_color)
	{
		top_left = init_color;
		top_right = init_color;
		bottom_right = init_color;
		bottom_left = init_color;
	}

	public VertexColour(Color tl_colour, Color tr_colour, Color br_colour, Color bl_colour)
	{
		top_left = tl_colour;
		top_right = tr_colour;
		bottom_right = br_colour;
		bottom_left = bl_colour;
	}

	public VertexColour(VertexColour vert_col)
	{
		top_left = vert_col.top_left;
		top_right = vert_col.top_right;
		bottom_right = vert_col.bottom_right;
		bottom_left = vert_col.bottom_left;
	}

	public VertexColour Clone()
	{
		return new VertexColour
		{
			top_left = top_left,
			top_right = top_right,
			bottom_right = bottom_right,
			bottom_left = bottom_left
		};
	}

	public VertexColour Add(VertexColour vert_col)
	{
		return new VertexColour
		{
			bottom_left = bottom_left + vert_col.bottom_left,
			bottom_right = bottom_right + vert_col.bottom_right,
			top_left = top_left + vert_col.top_left,
			top_right = top_right + vert_col.top_right
		};
	}

	public VertexColour Sub(VertexColour vert_col)
	{
		return new VertexColour
		{
			bottom_left = bottom_left - vert_col.bottom_left,
			bottom_right = bottom_right - vert_col.bottom_right,
			top_left = top_left - vert_col.top_left,
			top_right = top_right - vert_col.top_right
		};
	}

	public VertexColour Multiply(float factor)
	{
		return new VertexColour
		{
			bottom_left = bottom_left * factor,
			bottom_right = bottom_right * factor,
			top_left = top_left * factor,
			top_right = top_right * factor
		};
	}
}
