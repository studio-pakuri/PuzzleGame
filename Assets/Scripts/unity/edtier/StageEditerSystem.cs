using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using SFB;
using UnityEngine;
using UnityEngine.EventSystems;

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


    public void Save()
    {
        var extension = new[]
        {
            new ExtensionFilter("Json", "json"),
        };
        var path = StandaloneFileBrowser.SaveFilePanel("Save File", "", "", extension);
        JsonObject jsonObject = new();
        StageEncoder.Encode(new DictionaryFloorViewWrapper(floor), board, jsonObject);
        using Utf8JsonWriter writer = new(new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None));
        jsonObject.WriteTo(writer);
    }
}
