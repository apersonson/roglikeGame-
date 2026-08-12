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
		else if (ItemIndex == (int)Items.sword)
		{
			
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.sword);
		}
		else if(ItemIndex == (int)Items.shield)
		{
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.shield);
		}
		else if(ItemIndex == (int)Items.potionS)
		{
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.potionS);
		}
		else if(ItemIndex == (int)Items.potionL)
		{
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.potionL);

		}
		else if(ItemIndex == (int)Items.key)
		{
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.key);
		}
		else if(ItemIndex == (int)Items.treasure)
		{
			player.EmitSignal(Player.SignalName.SomethingChanged, Global.treasure);
			player.EmitSignal(Player.SignalName.ConditionChanged, Global.treasure);
			global.treasures++;
			if(global.treasures >= 5)
			{
				GetTree().ChangeSceneToFile("res://Scenes/clear!.tscn");
			}
		}
	}
	
}
enum Items
{
	candle = 71,
	sword = 1,
	shield = 26,
	potionS = 29,
	potionL = 30,
	key = 70,
	treasure = 72
}
