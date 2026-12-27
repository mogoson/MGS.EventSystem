/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  DisplayRaycaster.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/10/2026
 *  Description  :  Initial development version.
 *************************************************************************/

#if UNITY_2022_3_OR_NEWER
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MGS.EventSystem
{
    public class DisplayRaycaster : PhysicsRaycaster
    {
        public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
        {
#if UNITY_EDITOR
            eventData.displayIndex = Display.activeEditorGameViewTarget;
#endif
            if (eventData.displayIndex != eventCamera.targetDisplay)
            {
                return;
            }
            base.Raycast(eventData, resultAppendList);
        }
    }
}
#endif