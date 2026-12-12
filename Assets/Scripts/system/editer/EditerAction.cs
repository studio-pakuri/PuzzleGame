using System.Collections.Generic;
using System.Linq;

public delegate bool EditerAction(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor);

public static class StaticEditerActions
{
    public static bool DeleteMode(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor)
    {
        if (board.RemoveObject(vec, out _))
        {
            return true;
        }
        else if (floor.Remove(vec))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static EditerAction CreateFloorMode(FloorLayerTile tile)
    {
        return (vec, board, floor) =>
        {
            if (floor.ContainsKey(vec) && floor[vec] == tile) return false;
            floor[vec] = tile;
            return true;
        };
    }

    public static bool PutPlayerMode(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor)
    {
        var list = board.ToList();
        foreach (var (objectVec, boardObject) in list)
        {
            if (boardObject.type == BoardObjectTypes.PLAYER)
            {
                board.RemoveObject(objectVec, out _);
            }
        }
        board.SetObject(new BoardObject(BoardObjectTypes.PLAYER), vec);
        return true;
    }

    public static EditerAction CreateObjectMode(BoardObjectType type)
    {
        if (type == BoardObjectType.PLAYER) return PutPlayerMode;
        return (vec, board, floor) =>
        {
            board.SetObject(new BoardObject(type), vec);
            return true;
        };
    }
}