using Godot;
using System;

public partial class EasyStartButton : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Pressed += IfButtonPressed;
	}

	public void IfButtonPressed()
	{
		Global.levels = Levels.easy;
		GetTree().ChangeSceneToFile("res://Maps/game_easy.tscn");
	}
}
