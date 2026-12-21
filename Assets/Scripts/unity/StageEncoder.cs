using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

public static class StageEncoder
{
    public static void Encode(IFloorView floor, IBoardView board, JsonObject jsonObject)
    {
        int minX = 0;
        int minY = 0;
        int maxX = 0;
        int maxY = 0;
        bool isEmpty = true;
        foreach (var ((x, y), _) in floor)
        {
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
            isEmpty = false;
        }
        if (isEmpty) throw new InvalidOperationException("Floor is empty, cannot encode stage.");
        int sizeX = maxX - minX + 1;
        int sizeY = maxY - minY + 1;
        TileVec offset = new(-minX, -minY);

        JsonArray tileArray = new();
        for (int i = 0; i < sizeX * sizeY; i++)
        {
            TileVec vec = new TileVec(i % sizeX, i / sizeX) - offset;
            FloorLayerTile? tile = floor.GetTile(vec);
            tileArray.Add(tile.HasValue ? (int)tile.Value : (int?)null);
        }

        JsonArray objectArray = new();

        foreach (var (vec, boardObject) in board)
        {
            TileVec tileVec = vec + offset;
            JsonObject objectData = new();
            objectData["x"] = tileVec.x;
            objectData["y"] = tileVec.y;
            objectData["type"] = (int)boardObject.type;
            objectArray.Add(objectData);
        }

        JsonObject tileData = new();
        tileData["x"] = sizeX;
        tileData["y"] = sizeY;
        tileData["array"] = tileArray;
        jsonObject["tiles"] = tileData;
        jsonObject["objects"] = objectArray;
    }
}