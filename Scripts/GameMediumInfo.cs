using Godot;
using System;

public partial class GameMediumInfo : GameInfo
{
	public override void _Ready()
	{
		StartPos = new Vector2I(-13, -11); 
		hp = 100;
 		power = 50;
	}
}
