using System.Collections.Generic;

public delegate bool EditerAction(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor);

public static class StaticEditerActions
{
    public static bool DeleteMode(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor)
    {
        bool floorResult = floor.Remove(vec);
        bool boardResult = board.RemoveObject(vec, out _);
        return floorResult || boardResult;
    }
}