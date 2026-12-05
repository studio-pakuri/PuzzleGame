using System.Collections.Generic;

public interface IEditerMode
{
    public bool Write(TileVec vec, IWritableBoardView board, IDictionary<TileVec, FloorLayerTile> floor);
}