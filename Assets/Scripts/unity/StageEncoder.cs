using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

public static class StageEncoder
{
    public static void Encode(IFloorView floor, IBoardView board, JsonObject jsonObject)
    {
        Dictionary<TileVec, FloorLayerTile> dictionary = new(floor);
        if (dictionary.Count == 0) throw new ArgumentException();
        int minX = 0;
        int minY = 0;
        int maxX = 0;
        int maxY = 0;
        foreach (var (x, y) in dictionary.Keys)
        {
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }
        int sizeX = maxX - minX;
        int sizeY = maxY - minY;
        TileVec offset = new(-minX, -minY);

        JsonArray tileArray = new();
        for (int i = 0; i < sizeX * sizeY; i++)
        {
            TileVec vec = new TileVec(i % sizeX, i / sizeX) + offset;
            if (dictionary.TryGetValue(vec, out var tile))
            {
                tileArray.Add((int)tile);
            }
            else
            {
                tileArray.Add(null);
            }
        }

        JsonArray objectArray = new();

        foreach (var (vec, boardObject) in board)
        {
            TileVec tileVec = vec + offset;
            JsonObject objectData = new();
            objectData["x"] = tileVec.x;
            objectData["y"] = tileVec.y;
            objectData["type"] = (int)boardObject.type;
        }

        JsonObject tileData = new();
        tileData["x"] = sizeX;
        tileData["y"] = sizeY;
        tileData["array"] = tileArray;
        jsonObject["tiles"] = tileData;
        jsonObject["objects"] = objectArray;
    }
}