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
		player.ConditionChanged += dothis;
		player.TurnChanged += ModifyTurn;
		player.StartOff += Start;
	}
	public void Start()
	{
				label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n shields:{global.playerShield} turn:{global.turn} treasures:{global.treasures}/5";	

	}
	public void dothis(string diff)
	{
		if(diff.Contains(Global.power) || diff.Contains(Global.Playershp) || diff.Contains(Global.shield) || diff.Contains(Global.treasure))
		{
			label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n shields:{global.playerShield} turn:{global.turn} treasures:{global.treasures}/5";	
		}
		
	}
	public void ModifyTurn()
	{
					label.Text = $"Player's hp:{player.hp} Player's power:{player.power} \n shields:{global.playerShield} turn:{global.turn} treasures:{global.treasures}/5";	

	}
	
}
