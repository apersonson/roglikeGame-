using Godot;
using System;

public partial class Initializevars : Button
{
	[Signal]
	public delegate void DataChangedEventHandler();
	public override void _Ready()
	{
		Pressed += Pressedif;
	}
	private void Pressedif()
	{
		EmitSignal(SignalName.DataChanged);
		string SaveFilePath = "res://completeLevelsData.txt";
		using var file = FileAccess.Open(SaveFilePath, FileAccess.ModeFlags.Write);
	}
}
