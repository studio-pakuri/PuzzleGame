using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MenuPart : MonoBehaviour
{
    public Image image{get; private set;}
    public Button button{get; private set;}
    public TMPro.TMP_Text nameText{get; private set;}
    void Awake()
    {
        image = transform.Find("Icon/Image").GetComponent<Image>();
        button = transform.Find("Info/Button").GetComponent<Button>();
        nameText = transform.Find("Info/Name").GetComponent<TMPro.TMP_Text>();
    }
}
