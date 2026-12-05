using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageEditerUi : MonoBehaviour
{
    [SerializeField] StageEditerSystem stageEditerSystem;
    public void SetDeleteMode()
    {
        stageEditerSystem.SetAction(StaticEditerActions.DeleteMode);
    }
}
