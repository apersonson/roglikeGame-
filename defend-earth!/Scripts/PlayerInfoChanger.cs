using Godot;
using System;

public partial class PlayerInfoChanger : Node2D
{
	Player player;
	private Global global;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		global = GetNode<Global>("/root/Global");
		player = GetParent<Player>();
		player.GotItem += GotItem;
	}
	public void GotItem(int ItemIndex)
	{
		if (ItemIndex == (int)Items.candle)
		{
			DarknessControl.playerSight = 5;
			global.playerSight = DarknessControl.playerSight;
			DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid,
			 player.darktilegrid.LocalToMap(player.GlobalPosition), true);
		}
		if (ItemIndex == (int)Items.sword)
		{
			player.power+= 50;
			global.playerPower = player.power;
			global.playerattackDistance = 2;
			player.EmitSignal(Player.SignalName.SomethingChanged, $"{Global.power}{Global.sword}"); //power, sword
		}
	}
	
}
enum Items
{
	candle = 71,
	sword = 1
}
