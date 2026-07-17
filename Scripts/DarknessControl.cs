using Godot;
using System;

public partial class DarknessControl : Node2D
{
    private Global global;
    public static int playerSight = 3;
    
    public override void _Ready()
    {
		global = GetNode<Global>("/root/Global");
        if(!global.isitfirstLoad)
        {
            playerSight = global.playerSight;
        }
        
        }
    public static void MakeAroundLight(TileMapLayer darktilegrid, TileMapLayer actualtilegrid, Vector2I playerGridPos, bool isgray)
    {
        // We increase the cast bounds by 1. This gives us room to draw the "꼬다리" 
        // (the gray/black border) around the outside of the actual circular sight radius.
        int bounds = playerSight + 1;

        // 1. 시야 범위보다 한 칸 더 넓은 '테두리' 타일들을 순회하며 광선을 쏩니다.
        for (int x = -bounds; x <= bounds; x++)
        {
            CastRay(darktilegrid, actualtilegrid, playerGridPos, new Vector2I(playerGridPos.X + x, playerGridPos.Y - bounds), isgray);
            CastRay(darktilegrid, actualtilegrid, playerGridPos, new Vector2I(playerGridPos.X + x, playerGridPos.Y + bounds), isgray);
        }
        for (int y = -bounds + 1; y <= bounds - 1; y++) // Avoid hitting corners twice
        {
            CastRay(darktilegrid, actualtilegrid, playerGridPos, new Vector2I(playerGridPos.X - bounds, playerGridPos.Y + y), isgray);
            CastRay(darktilegrid, actualtilegrid, playerGridPos, new Vector2I(playerGridPos.X + bounds, playerGridPos.Y + y), isgray);
        }
    }

    private static void CastRay(TileMapLayer darktilegrid, TileMapLayer actualtilegrid, Vector2I start, Vector2I end, bool isgray)
    {
        // Bresenham's Line Algorithm setup (Replaces Lerp for perfect grid traversal)
        int x0 = start.X;
        int y0 = start.Y;
        int x1 = end.X;
        int y1 = end.Y;

        int dx = Math.Abs(x1 - x0);
        int dy = Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            Vector2I currentTile = new Vector2I(x0, y0);
            
            // Check true circular distance to round out the light shape
            float dist = start.DistanceTo(currentTile);

            // 1. 꼬다리 처리 (Edge border)
            // If the distance is greater than the player's sight, paint it gray/black and stop.
            if (dist > playerSight)
            {
                darktilegrid.SetCell(currentTile, 0, isgray ? Global.gray : Global.black);
                break; // Stop raycasting past the visual limit
            }

            // 2. 벽 체크 (Wall check) - 여기 진짜 맵 칸 데이타 얻어가지고 벽이면 에핵따 하고 멈추기
            bool isWall = false;
            TileData tileDataNow = actualtilegrid.GetCellTileData(currentTile);
            if (tileDataNow != null)
            {
                var checkItsWall = tileDataNow.GetCustomData(Global.iswall);
                if (checkItsWall.AsBool())
                {
                    isWall = true;
                }
            }

            if (isWall)
            {
                // Prevent walls from becoming transparent, paint them the border color, then stop.
                darktilegrid.SetCell(currentTile, 0, isgray ? Global.gray : Global.black);
                break;
            }
            else
            {
                // 3. 현재 타일의 안개를 지우기 (Clear fog for empty spaces)
				if(!isgray)
				{
					darktilegrid.SetCell(currentTile, 0, Global.black);
				}
				else
				{
					 darktilegrid.SetCell(currentTile, -1);
				}
               
            }

            // End loop if we reached the final destination coordinate
            if (x0 == x1 && y0 == y1) break;

            // Bresenham math to move to the exact next grid tile without skipping
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx) { err += dx; y0 += sy; }
        }
    }
   
}