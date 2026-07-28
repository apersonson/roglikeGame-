using Godot;
using System;

public partial class CandleBar : TextureProgressBar
{
	
	Global global;
	Inventory inventory;
	Player player;
	Vector2I currentTile;
	public override void _Ready()
	{
		global = GetNode<Global>("/root/Global");
		inventory = GetNode<Inventory>("../../CanvasLayer/UI/TextureRect");
		player = GetParent<Player>();
		player.TurnChanged += GetLow;
		inventory.CandleFill += CandleFill;
		if(Global.levels == Levels.easy)
		{
			MaxValue = 500;
			Value = global.candlefire;
		}
		
	}
	private void CandleFill()
	{
		if(Global.levels == Levels.easy)
		{
			MaxValue = 500;
			Value = global.candlefire;
			global.candlefire = 500;
		}
	}
	private void GetLow()
	{
		if(global.candlefire > 0)
		{
			global.candlefire -= 1;
		}
		else
		{
			if(global.candlefire <= 0)
					{
					currentTile = player.actualtilegrid.LocalToMap(player.GlobalPosition); 
					DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid ,currentTile, false);
					DarknessControl.playerSight = 3;
					DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid ,currentTile, true);
					}
		}
		Value = global.candlefire;
	}

	
}
