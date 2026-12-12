using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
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

    void OnPut()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        Vector2 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        TileVec tileVec = boardRenderer.tileVecConverter.TileVecFromScreenPosition(vector);
        if (editerAction != null)
        {
            bool result = editerAction(tileVec, board, floor);
            if (result) UpdateStage();
        }
    }

    void UpdateStage()
    {
        boardRenderer.UpdateStage(new DictionaryFloorViewWrapper(floor), board);
    }

    public void SetAction(EditerAction newEditerAction)
    {
        editerAction = newEditerAction;
    }
}
