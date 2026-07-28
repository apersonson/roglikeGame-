using Godot;
using System;

public partial class EnemyskelHPbar : TextureProgressBar
{
	private EnemySkel enemySkel;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		enemySkel = GetParent<EnemySkel>();
		enemySkel.EnemyHpChanged += Whenchanged;
		MaxValue = enemySkel.enemyMaxHP;
		Value = enemySkel.enemyHP;
	}
	public void Whenchanged()
	{
		if (!IsInsideTree()) 
        {
        return; 
        }
		MaxValue = enemySkel.enemyMaxHP;
		Value = enemySkel.enemyHP;
	}
	
}
