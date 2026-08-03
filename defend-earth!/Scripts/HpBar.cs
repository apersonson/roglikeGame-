using Godot;
using System;

public partial class HpBar : TextureProgressBar
{
	Player player;
	Global global;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		    	 global = GetNode<Global>("/root/Global");

		player = GetParent<Player>();
				 Callable.From(AfterPlayer).CallDeferred();

        
	}
	public void Start()
	{
		MaxValue = global.maxHP;
		Value = player.hp;
	}
	public  void dothis(string diff) //change later it as signal
	{
		if(diff.Contains(Global.Playershp))
		{
			MaxValue = global.maxHP;
		Value = player.hp;
		}
		
	}
	private void AfterPlayer()
	{
		if (!IsInsideTree()) 
        {
        return; 
        }
		 if (IsInstanceValid(this))
        {
			
		player.ConditionChanged+= dothis; //if there is a problem of signal with text ui, try to fix it then
		player.StartOff += Start;
        }
	}
}
