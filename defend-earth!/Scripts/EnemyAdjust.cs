using Godot;
using System;
using System.Collections.Generic;


public partial class EnemyAdjust : Node2D
{
	[Export] private PackedScene enemy;
    [Export] private TileMapLayer actualmap;

	List<Vector2I> coordis = new List<Vector2I>();
	List<Vector2> sizes = new List<Vector2>();
	List<string> spnames = new List<string>();
	List<int> maxhps = new List<int>();

    public override void _Ready()
    {
		string currentScenePath = GetTree().CurrentScene.SceneFilePath;
		if(Global.levels == Levels.easy)
		{
		if(currentScenePath == "res://Maps/map_2.tscn")
		{
			AddingEnemy(new Vector2I(28, -13),new Vector2(0.3f, 0.3f),"default", 70);
			AddingEnemy(new Vector2I(49, -24),new Vector2(0.6f, 0.6f),"boss", 210);
		}
		else if(currentScenePath == "res://Maps/map_3.tscn")
		{
			AddingEnemy(new Vector2I(14, -23),new Vector2(0.3f, 0.3f),"default", 70);
			AddingEnemy(new Vector2I(18, -23),new Vector2(0.3f, 0.3f),"default", 70);
			AddingEnemy(new Vector2I(120, -33),new Vector2(0.3f, 0.3f),"boss", 105);
			AddingEnemy(new Vector2I(125, -33),new Vector2(0.3f, 0.3f),"default", 70);
			AddingEnemy(new Vector2I(93, -25),new Vector2(0.3f, 0.3f),"boss", 105);
		}
		}
		EnemyIns(coordis, sizes, spnames, maxhps);
    }

	private void EnemyIns(List<Vector2I> coords, List<Vector2> sizs, List<string> spnams, List<int> maxhps)
	{
		for(int i = 0; i < coords.Count; i++)
		{
			EnemySkel dupedenemy = enemy.Instantiate<EnemySkel>();
        	AddChild(dupedenemy);
			AnimatedSprite2D enemysp = dupedenemy.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
			enemysp.Animation = spnams[i];
			dupedenemy.enemyMaxHP = maxhps[i];
			dupedenemy.enemyHP = maxhps[i];
        	// Set position (must be done after AddChild)
			dupedenemy.Scale = sizs[i];
        	dupedenemy.GlobalPosition = actualmap.MapToLocal(coords[i]);
		}
		coordis.Clear();
		sizes.Clear();
		spnames.Clear();
	}
	private void AddingEnemy(Vector2I coordi, Vector2 size, string spname, int maxhp)
	{
		coordis.Add(coordi);
		sizes.Add(size);
		spnames.Add(spname);
		maxhps.Add(maxhp);
	}
}
