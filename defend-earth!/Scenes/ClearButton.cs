using Godot;
using System;

public partial class ClearButton : Button
{
	Global global;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		global = GetNode<Global>("/root/Global");
		if(Global.levels == Levels.easy)
		{
			using var file = FileAccess.Open("res://completeLevelsData.txt", FileAccess.ModeFlags.Write);
			file.StoreVar((int)Global.levels);
		}
		Pressed += Ifpressed;
	}
	private void Ifpressed ()
	{
		global.InitializeVars();
		GetTree().ChangeSceneToFile("res://Scenes/startmenu.tscn");
	}
}
