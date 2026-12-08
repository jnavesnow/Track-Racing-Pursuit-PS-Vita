using System;

[Flags]
public enum LevelFlags
{
	none = 0,
	race = 1,
	advanced = 2,
	tested = 4,
	Ctf = 0x10,
	dm = 0x20
}
