using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MyHeroMod.content.System.TileDestructionHelper
{
    public static class TileDestructionHelper
    {
        public static void DestroyTilesInRadius(Vector2 worldCenter, int radiusTiles, bool killWalls = false)
        {
            
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int centerX = (int)(worldCenter.X / 16f);
            int centerY = (int)(worldCenter.Y / 16f);

            int minX = Utils.Clamp(centerX - radiusTiles, 0, Main.maxTilesX - 1);
            int maxX = Utils.Clamp(centerX + radiusTiles, 0, Main.maxTilesX - 1);
            int minY = Utils.Clamp(centerY - radiusTiles, 0, Main.maxTilesY - 1);
            int maxY = Utils.Clamp(centerY + radiusTiles, 0, Main.maxTilesY - 1);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    float dx = x - centerX;
                    float dy = y - centerY;
                    if (dx * dx + dy * dy > radiusTiles * radiusTiles)
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile == null)
                        continue;

                    bool canKillTile = tile.HasTile && !IsProtectedTile(tile) && WorldGen.CanKillTile(x, y);

                    if (canKillTile)
                    {
                        WorldGen.KillTile(x, y, fail: false, effectOnly: false, noItem: false);
                    }

                    if (killWalls && tile.WallType > 0)
                    {
                        WorldGen.KillWall(x, y, fail: false);
                    }
                }
            }

            if (Main.netMode == NetmodeID.Server)
            {
                int size = (radiusTiles * 2) + 2;
                NetMessage.SendTileSquare(-1, centerX, centerY, size);
            }
        }

        private static bool IsProtectedTile(Tile tile)
        {
            return TileID.Sets.BasicChest[tile.TileType]
                || Main.tileDungeon[tile.TileType]
                || tile.TileType == TileID.LihzahrdBrick
                || tile.TileType == TileID.BlueDungeonBrick
                || tile.TileType == TileID.GreenDungeonBrick
                || tile.TileType == TileID.PinkDungeonBrick
                || tile.TileType == TileID.DemonAltar
                || tile.TileType == TileID.ShadowOrbs
                || tile.TileType == TileID.Explosives; 
        }
    }
}