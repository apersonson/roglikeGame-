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
	public  void dothis(string diff) //change later it as signal
	{
		if(diff.Contains(Global.Playershp))
		{
			MaxValue = player.maxHP;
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
			MaxValue = player.maxHP;
		Value = player.hp;
		player.SomethingChanged+= dothis; //if there is a problem of signal with text ui, try to fix it then
        }
	}
}
