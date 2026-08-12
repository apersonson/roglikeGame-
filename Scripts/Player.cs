using Godot;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

//next time. ill use enum more TT
//items, candle, maxhp, enemys, maps that's what changes when the level changes

public partial class Player : CharacterBody2D
{
	[Signal]
    public delegate void GotItemEventHandler(int ItemIndex);

	[Signal]
	//diff can be:sword, candle and add if you need!
	public delegate void SomethingChangedEventHandler(string diff); //it is only for items
	
	[Signal]
	//power, hp, shield
	public delegate void ConditionChangedEventHandler(string cdiff);

	[Signal]
	public delegate void TurnChangedEventHandler();
	[Signal]
	public delegate void candleOffEventHandler();
	[Signal]
	public delegate void StartOffEventHandler();
	[Signal]
	public delegate void SoundEventHandler(int soundis);
	[Export]
	public TileMapLayer darktilegrid; 
	[Export]
	public TileMapLayer actualtilegrid;
	[Export]
	public TileMapLayer Itemtilegrid;
	public AnimatedSprite2D MyAnime;
	private AttackControl attackControl;
	private Inventory inventory;

	Vector2I PositionBeforeMove;
	Vector2I startpos;	
	public int hp;
	public int power;
	public string carryWhat = "default";

	public GameInfo info;
	private Global global;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CallDeferred(nameof(Waitand));
    	
	}
	public void Waitand()
	{
		 global = GetNode<Global>("/root/Global");
		MyAnime = GetNode<AnimatedSprite2D>("./anime");
		attackControl = GetNode<AttackControl>("./AttackControl");
		inventory = GetNode<Inventory>("../CanvasLayer/UI/TextureRect");
		darktilegrid.Visible = true;
		//if there a hard mode added, then add more
		if(Global.levels == Levels.easy)
		{
			info = GetParentOrNull<GameEasyInfo>(); 

		}
		else if(Global.levels == Levels.medium)
		{
			info = GetParentOrNull<GameMediumInfo>(); 
		}
		if(info != null && global.isitfirstLoad)
		{
			GlobalPosition = darktilegrid.MapToLocal(info.StartPos);
			hp = info.hp;
			global.maxHP = info.hp;
			power = info.power;
			DarknessControl.playerSight = 3;
			DarknessControl.MakeAroundLight(darktilegrid, actualtilegrid ,info.StartPos, true);

		} 
		else
		{
			Vector2I tiledStart = darktilegrid.LocalToMap(GlobalPosition);
			GlobalPosition = darktilegrid.MapToLocal(tiledStart);
			hp = global.playerHP;
			power = global.playerPower;
			MyAnime.Play(global.playerAnime);
			DarknessControl.MakeAroundLight(darktilegrid, actualtilegrid ,darktilegrid.LocalToMap(GlobalPosition), true);
			EmitSignal(SignalName.ConditionChanged, $"{Global.Playershp}{Global.power}");
		}
		inventory.HandUse+= Animechange;
		attackControl.Attack += Attackanime;
		ConditionChanged += CheckThings;
		EmitSignal(SignalName.StartOff);
	}
	//check if there is more than one input
	public override void _UnhandledInput(InputEvent @event)
{
    // 방향 입력 확인
    Vector2I dir = Vector2I.Zero;
    if (@event.IsActionPressed("up"))    dir = Vector2I.Up;
    else if (@event.IsActionPressed("down"))  dir = Vector2I.Down;
    else if (@event.IsActionPressed("left"))  dir = Vector2I.Left;
    else if (@event.IsActionPressed("right")) dir = Vector2I.Right;

    if (dir != Vector2I.Zero)
    {
        Move(dir);
		global.turn++;
		EmitSignal(SignalName.TurnChanged);
		EmitSignal(SignalName.Sound, (int)SoundKindOf.walk);
	}
}
	
	public void Move(Vector2I dir)
	{
		if (!IsInsideTree()) 
        {
        return; 
        }
		bool wasWall = true;
        //현재 내가 몇 번째 칸에 있는지부터 구함
        Vector2I currentTile = actualtilegrid.LocalToMap(GlobalPosition); 
       
        //그 칸에서 방향만큼 더함 (예: 5번 칸 + 1번 칸 = 6번 칸)
        Vector2I TileToGo = currentTile + dir;
        //이전 위치 저장
        PositionBeforeMove = currentTile;
		
		//I will get cell info to check if I'm on the wall cell later, to do this, use =custom tile data.
		//and I did it
		 //만일 아래 실제 맵 타일 데이타가 벽이라면 이동 안하고 튕겨지기 구현 함
		TileData tileToGoDataNow = actualtilegrid.GetCellTileData(TileToGo);
		TileData ItemToGoTileData = Itemtilegrid.GetCellTileData(TileToGo);
		if(tileToGoDataNow != null)
			{
				var checkItsEnd = tileToGoDataNow.GetCustomData(Global.isgotoanother);
				if(checkItsEnd.AsBool())
				{
					global.isitfirstLoad = false;
					global.playerHP = this.hp;
                    global.playerPower = this.power;
    				global.playerAnime = this.MyAnime.Animation;
					string currentScenePath = GetTree().CurrentScene.SceneFilePath;   
					if(currentScenePath == $"res://Maps/map_{global.MapN}.tscn" && global.MapN!=1)
					{
						GetTree().ChangeSceneToFile($"res://Maps/map_{global.MapN+1}.tscn");
					}
					else
				{
					GetTree().ChangeSceneToFile("res://Maps/map_2.tscn");
				}
				global.MapN++;
				}
				var checkItsWall = tileToGoDataNow.GetCustomData(Global.iswall);
				if(!checkItsWall.AsBool())
				{
					wasWall = false;
					 GlobalPosition = actualtilegrid.MapToLocal(TileToGo);
					 //make gray tiles I made black
					DarknessControl.MakeAroundLight(darktilegrid, actualtilegrid ,currentTile, false);
					DarknessControl.MakeAroundLight(darktilegrid, actualtilegrid ,TileToGo, true);

				} //prevents movearoundlight works not properly
			}
			if (ItemToGoTileData != null && !wasWall)
				{
					if(inventory.items.Count >= 16)
					{
						return;
					}
				int ItemIndex = ItemToGoTileData.GetCustomData(Global.itemindex).AsInt32();
				EmitSignal(SignalName.GotItem, ItemIndex);
				Itemtilegrid.SetCell(TileToGo, -1);
				}

	
	}
	public void Animechange()
	{
		if(carryWhat == Global.sword)
		{
			MyAnime.Animation = Global.sword;
		MyAnime.Play(Global.sword);
		global.playerAnime = Global.sword;
		}
		
		
	}
	private async void Attackanime(int power, Vector2 playerPos)
	{
		if (!IsInsideTree()) 
        {
        return; 
        }
		if(MyAnime.Animation == "default") 		MyAnime.Play("punchAttack");
		if(MyAnime.Animation == Global.sword) MyAnime.Play("swordAttack");
		global.turn++;
		EmitSignal(SignalName.TurnChanged);
		if (!IsInsideTree()) {return; }
  		await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout);
		if (!GodotObject.IsInstanceValid(this) || !IsInsideTree())
		{
          return;
		}
  		 MyAnime.Animation = global.playerAnime;
		 MyAnime.Play(global.playerAnime);
	}
	private void CheckThings(string diff)
	{

		if(hp <= 0)
		{
			inventory.HandUse-= Animechange;
		attackControl.Attack -= Attackanime;
		ConditionChanged -= CheckThings;
			global.InitializeVars();
			GetTree().ChangeSceneToFile("res://Scenes/startmenu.tscn");
		}
	}


}
