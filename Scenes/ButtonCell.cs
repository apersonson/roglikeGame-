using Godot;
using System;

public partial class ButtonCell : TextureButton
{
	Inventory inventory;
    Player player;
    Global global;
	public string whatItemButton;
    public override void _Ready()
    {
        Pressed += PressedMethod;
       
        Callable.From(InitializeParent).CallDeferred();

    }
	private void InitializeParent()
	{
        if (!IsInsideTree()) 
        {
        return; 
        }
        if(IsInstanceValid(this))
        {
          if(whatItemButton == null)
        {
            return;
        }
		inventory = GetNodeOrNull<Inventory>("../..");
        global = GetNode<Global>("/root/Global");
        player = GetNode<Player>("../../../../../Player");   
        }
	}
	public void ChangeTexture(float x, float y, float width, float height)
    {
        if (TextureNormal is AtlasTexture atlasTex)
		{
			//make its texture individual
            AtlasTexture uniqueAtlas = (AtlasTexture)atlasTex.Duplicate();
            uniqueAtlas.Region = new Rect2(x, y, width, height);
            
            // 독립된 텍스처를 내 버튼에 꽂아주기
            TextureNormal = uniqueAtlas;
		}
    }

    private void PressedMethod()
    {
        if (!IsInsideTree()) 
        {
        return; 
        }
        if(whatItemButton.Contains(Global.sword))
        {
            player.power= 100;
			global.playerPower = player.power;
			global.playerattackDistance = 2;
            inventory.EmitSignal(Inventory.SignalName.SwordUse);
            player.EmitSignal(Player.SignalName.ConditionChanged, Global.power);
            QueueFree();
        }
        else if(whatItemButton.Contains(Global.candle))
        {
            DarknessControl.playerSight = 5;
			global.playerSight = DarknessControl.playerSight;
			DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid,
			 player.darktilegrid.LocalToMap(player.GlobalPosition), true);
            QueueFree();
        }
         global.turn++;
            player.EmitSignal(Player.SignalName.TurnChanged);
    }
	
}
