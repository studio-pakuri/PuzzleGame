using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageEditerUi : MonoBehaviour
{
    [SerializeField] StageEditerSystem stageEditerSystem;
    [SerializeField] GameObject menuPart;
    [SerializeField] GameObject content;
    [SerializeField] TileMenuData[] tileMenuDatas;
    [SerializeField] ObjectMenuData[] objectMenuDatas;
    public void Start()
    {
        foreach (TileMenuData data in tileMenuDatas)
        {
            GameObject part = Instantiate(menuPart);
            MenuPart menu = part.GetComponent<MenuPart>();
            menu.nameText.text = data.name;
            menu.image.sprite = data.sprite;
            EditerAction action = StaticEditerActions.CreateFloorMode(data.tile);
            menu.button.onClick.AddListener(() =>
            {
                stageEditerSystem.SetAction(action);
            });
            part.transform.SetParent(content.transform);
        }
        foreach (ObjectMenuData data in objectMenuDatas)
        {
            GameObject part = Instantiate(menuPart);
            MenuPart menu = part.GetComponent<MenuPart>();
            menu.nameText.text = data.name;
            menu.image.sprite = data.sprite;
            EditerAction action = StaticEditerActions.CreateObjectMode(data.type);
            menu.button.onClick.AddListener(() =>
            {
                stageEditerSystem.SetAction(action);
            });
            part.transform.SetParent(content.transform);
            
        }
    }

    public void SetDeleteMode()
    {
        stageEditerSystem.SetAction(StaticEditerActions.DeleteMode);
    }

}
