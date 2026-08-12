using Godot;
using System;

public partial class PSoundControl : Node2D
{
	Player player;
	AttackControl attackControl;
	AudioStreamPlayer2D audiowalk;
	AudioStreamPlayer2D audioattacksword;
	AudioStreamPlayer2D audioattackpunch;
	int loud = 0;
	public override void _Ready()
	{
		player = GetParent<Player>();
		attackControl = GetParent().GetNode<AttackControl>("AttackControl");
		audiowalk = GetParent().GetNode<AudioStreamPlayer2D>("walksound");
	 	audioattackpunch = GetParent().GetNode<AudioStreamPlayer2D>("punchsound");
		audioattacksword = GetParent().GetNode<AudioStreamPlayer2D>("swordsound");
		player.Sound+= SoundDO;
	}
	private async void SoundDO(int soundis)
	{
		if(!IsInsideTree())
		{
			return;
		}
		if(soundis == (int)SoundKindOf.attackpunch)
		{
			audioattackpunch.Play();
		}
		else if(soundis == (int)SoundKindOf.attacksword)
		{
			audioattacksword.Play();
		}
		else if(soundis == (int)SoundKindOf.walk)
		{
			audiowalk.VolumeDb = -(float)loud;
			audiowalk.Play();
		}
		loud++;
		await ToSignal(GetTree().CreateTimer(1.3f), SceneTreeTimer.SignalName.Timeout);
		loud--;
	}
	
}
public enum SoundKindOf
{
	walk = 0,
	attackpunch = 1,
	attacksword = 2
}
