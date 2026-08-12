using Godot;
using System;

public partial class EnemySkel : CharacterBody2D
{
    Player player;
    private TileMapLayer actualmap;
    private AttackControl attackControl;
    private AStarGrid2D astarGrid = new AStarGrid2D();
    private AnimatedSprite2D anime;
    private AudioStreamPlayer2D audio;

    private Global global;
    
    [Signal]
    public delegate void EnemyHpChangedEventHandler();

    public int enemyMaxHP;
    public int enemyHP;
    public int attack;
    public int attackdistance; 

    public override void _Ready()
    {
        player = GetParent().GetNode<Player>("%Player");
        actualmap = GetParent().GetNode<TileMapLayer>("%ActualMapLayer");
        attackControl = player.GetNode<AttackControl>("AttackControl");
        anime = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        audio = GetNode<AudioStreamPlayer2D>("attack");

        global = GetNode<Global>("/root/Global");
        Vector2I tiledStart = actualmap.LocalToMap(GlobalPosition);
			GlobalPosition = actualmap.MapToLocal(tiledStart);
        if (attackControl == null)
            attackControl = GetNode<AttackControl>("../Player/AttackControl");
        
        player.TurnChanged += MoveandDoSomething;
        attackControl.Attack += ifAttacked;
        astarGrid.Region = actualmap.GetUsedRect();
        astarGrid.CellSize = actualmap.TileSet.TileSize;
        astarGrid.Update();
        BakeTileMapWalls(astarGrid, actualmap);
    }

    private void MoveandDoSomething()
    {
        if (!IsInsideTree()) 
        {
        return; 
        }
        if (!GodotObject.IsInstanceValid(this)) return;

        Vector2I playerTilePos = actualmap.LocalToMap(player.GlobalPosition);
        Vector2I enemyTilePos = actualmap.LocalToMap(GlobalPosition);
        if(playerTilePos.X >= enemyTilePos.X)
        {
            anime.FlipH = false;
        }
        else if(playerTilePos.X < enemyTilePos.X)
        {
            anime.FlipH = true;
        }
       int distance = Mathf.Max(
            Mathf.Abs(playerTilePos.X - enemyTilePos.X), 
            Mathf.Abs(playerTilePos.Y - enemyTilePos.Y)
        );
        if(distance > 7)
        {
            return;
        }
         
        //Use Godot's specific Array type holding Vector2I
        Godot.Collections.Array<Vector2I> paths = astarGrid.GetIdPath(enemyTilePos, playerTilePos);

        //ALWAYS check if a valid next step exists before grabbing index [1]!
        //If you are already at the target, or the path is blocked, paths[1] will crash the game.
        if (paths.Count > attackdistance) 
        {
            // FIXED: Added MapToLocal so grid numbers turn into pixel offsets properly
            Vector2 localPos = actualmap.MapToLocal(paths[1]);
            GlobalPosition = actualmap.ToGlobal(localPos);
            audio.VolumeDb = -20f;
            audio.Play();
        }
        else if (paths.Count <= attackdistance)
        {
            Vector2 localPos = actualmap.MapToLocal(paths[0]);
            GlobalPosition = actualmap.ToGlobal(localPos);
            if(player.hp-global.playerShield > 0)
            {
                global.playerHP -= attack-global.playerShield;
            player.hp -= attack-global.playerShield;
            }
              //I think I can put some attack anime in here but let's do later
            player.EmitSignal(Player.SignalName.ConditionChanged, $"{Global.Playershp}");
            audio.VolumeDb = 0f;
            audio.Play();
        }
        
    }

    private void ifAttacked(int power, Vector2 playerPos)
    {
        if (!IsInsideTree()) 
        {
        return; 
        }
        if (!GodotObject.IsInstanceValid(this)) return;

        Vector2I playerTilePos = actualmap.LocalToMap(playerPos);
        Vector2I enemyTilePos = actualmap.LocalToMap(GlobalPosition);

        int distance = Mathf.Max(
            Mathf.Abs(playerTilePos.X - enemyTilePos.X), 
            Mathf.Abs(playerTilePos.Y - enemyTilePos.Y)
        );

        if (distance <= global.playerattackDistance)
        {
            enemyHP -= power;
             if(enemyHP <= 0)
            {
                die();
            }      
           EmitSignal(SignalName.EnemyHpChanged);
        }
    }

    private void BakeTileMapWalls(AStarGrid2D astarGrid, TileMapLayer actualtilegrid)
{
    if (actualtilegrid == null || astarGrid == null) return;

    // 1. Loop through every single tile that has been drawn on your map
    foreach (Vector2I cell in actualtilegrid.GetUsedCells())
    {
        TileData tileData = actualtilegrid.GetCellTileData(cell);
        
        if (tileData != null)
        {
            // 2. Grab the custom data using your Global.iswall variable
            Variant wallData = tileData.GetCustomData(Global.iswall);
            
            // 3. If it's a wall, set it as solid in the A* grid
            if (wallData.VariantType == Variant.Type.Bool && wallData.AsBool() == true)
            {
                astarGrid.SetPointSolid(cell, true);
            }
        }
    }
}
private void die()
    {
       if (player != null)
                player.TurnChanged -= MoveandDoSomething;
                if (attackControl != null)
                attackControl.Attack -= ifAttacked;

                QueueFree(); 
    }
}