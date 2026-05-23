using Godot;
using System;

public partial class Ui : Control
{
	[Export]
	Player player;
	private Global global;
	Label label;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		global = GetNode<Global>("/root/Global");
		label = GetNode<Label>("info");
		label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n turn:{global.turn}";	
		player.SomethingChanged += dothis;
		player.TurnChanged += ModifyTurn;
	}
	public void dothis(string diff)
	{
		if(diff.Contains(Global.power) || diff.Contains(Global.Playershp))
		{
			label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n turn:{global.turn}";	
		}
		
	}
	public void ModifyTurn()
	{
					label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n turn:{global.turn}";	

	}
	
}
