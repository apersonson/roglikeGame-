using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

public partial class GameEasyInfo : GameInfo
{
	public override void _Ready()
	{
		StartPos = new Vector2I(-13, -11); 
		hp = 100;
 		power = 50;
	}
}