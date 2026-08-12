using Godot;
using System;

public partial class ButtonCell : TextureButton
{
	Inventory inventory;
    Player player;
    Global global;
	public string whatItemButton;
    public int index;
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
            player.carryWhat = Global.sword;
            inventory.EmitSignal(Inventory.SignalName.HandUse);
            player.EmitSignal(Player.SignalName.ConditionChanged, Global.power);
        }
        else if(whatItemButton.Contains(Global.candle))
        {
            DarknessControl.playerSight = 5;
			global.playerSight = DarknessControl.playerSight;
			DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid,
			 player.darktilegrid.LocalToMap(player.GlobalPosition), true);
            inventory.EmitSignal(Inventory.SignalName.CandleFill);
        }
        else if(whatItemButton.Contains(Global.shield))
        {
            global.playerShield+= 20;
             
            player.EmitSignal(Player.SignalName.ConditionChanged, Global.shield);
        }
        else if(whatItemButton.Contains(Global.potionS))
        {
            player.hp+= 20;
            player.EmitSignal(Player.SignalName.ConditionChanged, Global.Playershp);
        }
        else if(whatItemButton.Contains(Global.potionL))
        {
            player.hp+= 40;
            player.EmitSignal(Player.SignalName.ConditionChanged, Global.Playershp);
        }
        else if(whatItemButton.Contains(Global.key))
        {
            UseKey();
        }
        else if(whatItemButton.Contains(Global.treasure))
        {
            inventory.EmitSignal(Inventory.SignalName.Alert, "You can not use treasure");

        }
        if(player.hp >= 100)
            {
                player.hp = 100;   
            }
        global.turn++;
        player.EmitSignal(Player.SignalName.TurnChanged);
        if(whatItemButton.Contains(Global.treasure))
        {
            return;
        }
         
        inventory.items.RemoveAt(index);
        global.infoOfitems.RemoveAt(index);
        foreach(var item in inventory.items)
        {
            if(item.index > index)
            {
                item.index--;
            }
        }
        
                    QueueFree();

    }
	private void UseKey()
    {
        Vector2I findfrom = player.actualtilegrid.LocalToMap(player.GlobalPosition);
        for(int i = -1; i <= 1; i++)
        {
            for(int j = -1; j <= 1; j++)
            {
                Vector2I getHere = new Vector2I(findfrom.X+i, findfrom.Y+j);
                TileData tileData = player.actualtilegrid.GetCellTileData(getHere);
                if(tileData == null){return;}
                var checkCanBeUsed = tileData.GetCustomData(Global.useKey);
                if(checkCanBeUsed.AsBool())
                {
                    player.actualtilegrid.SetCell(getHere,0, new Vector2I(13, 3));		

                }
            }
        }
        DarknessControl.MakeAroundLight(player.darktilegrid, player.actualtilegrid ,findfrom, true);
    }
}
 