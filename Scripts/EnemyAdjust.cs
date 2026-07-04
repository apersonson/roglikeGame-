using Godot;
using System;
using System.Collections.Generic;


public partial class EnemyAdjust : Node2D
{
	[Export] private PackedScene enemy;
    [Export] private TileMapLayer actualmap;

	 List<Vector2I> coordis = new List<Vector2I>();

    public override void _Ready()
    {
		string currentScenePath = GetTree().CurrentScene.SceneFilePath;   
		if(currentScenePath == "res://Maps/map_2.tscn")
		{
			coordis.Add(new Vector2I(28, -13));
		}
		EnemyIns(coordis);
    }

	private void EnemyIns(List<Vector2I> coords)
	{
		for(int i = 0; i < coords.Count; i++)
		{
			EnemySkel dupedenemy = enemy.Instantiate<EnemySkel>();
        	AddChild(dupedenemy);
        	// Set position (must be done after AddChild)
			dupedenemy.Scale = new Vector2(0.3f, 0.3f);
        	dupedenemy.GlobalPosition = actualmap.MapToLocal(coords[i]);
		}
		coordis.Clear();

	}
}
