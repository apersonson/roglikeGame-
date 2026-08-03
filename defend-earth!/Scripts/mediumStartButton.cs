using Godot;
using System;

public partial class mediumStartButton : Button
{
	Initializevars initializevars;
	string SaveFilePath = "res://completeLevelsData.txt";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Visible = false;
		initializevars = GetParent().GetNode<Initializevars>("Button3");
		initializevars.DataChanged += HideIt;
		Pressed += IfButtonPressed;
		if (!FileAccess.FileExists(SaveFilePath)){return;}

		using var file = FileAccess.Open(SaveFilePath, FileAccess.ModeFlags.Read);
		if (file.GetLength() < 4){return;}
		int islevelcleared = (int)file.GetVar();
		if(islevelcleared >= (int)Levels.easy)
		{
			Visible = true;
		}
				file.Close();

		
	}
	public void IfButtonPressed()
	{
		Global.levels = Levels.medium;
		GetTree().ChangeSceneToFile("res://Maps/game_medium.tscn");
	}
	private void HideIt()
	{
		Visible = false;
	}
}
