using Godot;
using System;
using System.Runtime.Serialization;

public partial class ItemControl : Node2D
{
	TileMapLayer itemlayer;
	Vector2I candle = new Vector2I(6,8);
	Vector2I treasure = new Vector2I(7,8);
	Vector2I potionL = new Vector2I(5,3);
	Vector2I potionS = new Vector2I(4,3);
	Vector2I shield = new Vector2I(1,3);
	Vector2I sword = new Vector2I(0,0);
	Vector2I key = new Vector2I(5,8);


	public override void _Ready()
	{
		 itemlayer = GetParent().GetNode<TileMapLayer>("Layers/ItemMapLayer");
		 string currentScenePath = GetTree().CurrentScene.SceneFilePath;
		if(Global.levels == Levels.easy)
		{
			if(currentScenePath == "res://Maps/game_easy.tscn")
			{
				Addtile(new Vector2I(-10, -12), candle);
				Addtile(new Vector2I(-9, 0), candle);
				Addtile(new Vector2I(21, -22), candle);
				Addtile(new Vector2I(22, -22), candle);
			}
			else if(currentScenePath == "res://Maps/map_2.tscn")
			{
				Addtile(new Vector2I(2, -19), sword);
				Addtile(new Vector2I(61, -23), key);
			}
			else if(currentScenePath == "res://Maps/map_3.tscn")
			{
				Addtile(new Vector2I(12, -20), potionS);
				Addtile(new Vector2I(13, -20), potionL);
				Addtile(new Vector2I(14, -20), potionS);
				Addtile(new Vector2I(33, -20), potionS);
				Addtile(new Vector2I(33, -21), potionS);
				Addtile(new Vector2I(85, -23), potionL);
				Addtile(new Vector2I(101, -23), potionS);
				Addtile(new Vector2I(102, -23), potionS);
				Addtile(new Vector2I(119, -37), shield);
				Addtile(new Vector2I(196, -19), treasure);
				Addtile(new Vector2I(196, -20), treasure);
				Addtile(new Vector2I(196, -21), treasure);
				Addtile(new Vector2I(196, -22), treasure);
				Addtile(new Vector2I(196, -23), treasure);
			}
		}
		if(Global.levels == Levels.medium)
			{
				if(currentScenePath == "res://Maps/game_medium.tscn")
				{
				Addtile(new Vector2I(-9, 0), candle);
				Addtile(new Vector2I(22, -22), candle);
				Addtile(new Vector2I(49, -17), candle);
				}
				else if(currentScenePath == "res://Maps/map_2.tscn")
				{
				Addtile(new Vector2I(-11, -11), potionL);
				Addtile(new Vector2I(42, -2), sword);
				Addtile(new Vector2I(43, -2), potionL);
				Addtile(new Vector2I(44, -2), potionS);
				Addtile(new Vector2I(45, -2), potionS);
				}
				else if(currentScenePath == "res://Maps/map_3.tscn")
				{
				Addtile(new Vector2I(12, -20), potionS);
				Addtile(new Vector2I(33, -20), potionS);
				Addtile(new Vector2I(33, -21), potionS);
				Addtile(new Vector2I(85, -23), potionL);
				Addtile(new Vector2I(101, -23), potionS);
				Addtile(new Vector2I(119, -37), shield);
				Addtile(new Vector2I(196, -19), treasure);
				Addtile(new Vector2I(196, -20), treasure);
				Addtile(new Vector2I(196, -21), treasure);
				Addtile(new Vector2I(196, -22), treasure);
				Addtile(new Vector2I(196, -23), treasure);
				Addtile(new Vector2I(130, -9), potionL);
				Addtile(new Vector2I(131, -9), potionL);

				}
			}
	}
	private void Addtile(Vector2I coord, Vector2I atla)
	{
		itemlayer.SetCell(coord,0, atla);		
	}
	
}
