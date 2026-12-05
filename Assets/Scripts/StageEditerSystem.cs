using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class StageEditerSystem : MonoBehaviour
{
    public BoardRenderer boardRenderer;
    EditerAction editerAction;
    readonly Dictionary<TileVec, FloorLayerTile> floor = new();
    readonly MutableBoardState board = new();
    void Start()
    {
        boardRenderer.CreateStage(new DictionaryFloorViewWrapper(floor), board);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown((int)MouseButton.LeftMouse))
        {
            Vector2 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            TileVec tileVec = boardRenderer.tileVecConverter.TileVecFromScreenPosition(vector);
            if (editerAction != null)
            {
                bool result = editerAction(tileVec, board, floor);
                if (result) boardRenderer.UpdateStage(new DictionaryFloorViewWrapper(floor), board);
            }
        }
    }

    public void SetAction(EditerAction newEditerAction)
    {
        editerAction = newEditerAction;
    }
}
