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
		if (!IsInsideTree()) 
        {
        return; 
        }
		if (ItemIndex == (int)Items.candle)
		{
			
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.candle);

		}
		if (ItemIndex == (int)Items.sword)
		{
			
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.sword); //power, sword
		}
	}
	
}
enum Items
{
	candle = 71,
	sword = 1
}
