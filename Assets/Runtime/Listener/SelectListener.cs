/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  SelectListener.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/10/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using UnityEngine.EventSystems;

namespace MGS.EventSystem
{
    public class SelectListener : EventListener,
    ISelectHandler, IDeselectHandler,
    ISubmitHandler, ICancelHandler
    {
        public event Action<BaseEventData> OnSelectEvent;
        public event Action<BaseEventData> OnDeselectEvent;
        public event Action<BaseEventData> OnSubmitEvent;
        public event Action<BaseEventData> OnCancelEvent;

        public void OnSelect(BaseEventData eventData)
        {
            OnSelectEvent?.Invoke(eventData);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            OnDeselectEvent?.Invoke(eventData);
        }

        public void OnSubmit(BaseEventData eventData)
        {
            OnSubmitEvent?.Invoke(eventData);
        }

        public void OnCancel(BaseEventData eventData)
        {
            OnCancelEvent?.Invoke(eventData);
        }

        public override void Clear()
        {
            OnSelectEvent = null;
            OnDeselectEvent = null;
            OnSubmitEvent = null;
            OnCancelEvent = null;
        }
    }
}