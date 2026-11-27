using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class InputFieldListener : SelectListener, IUpdateSelectedHandler, IEventSystemHandler
	{
		[SerializeField]
		public MoveEvent OnMoveEvent = new MoveEvent();

		[SerializeField]
		public SubmitEvent OnSubmitEvent = new SubmitEvent();

		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				AxisEventData axisEventData = new AxisEventData(EventSystem.current);
				axisEventData.moveDir = MoveDirection.Left;
				OnMoveEvent.Invoke(axisEventData);
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				AxisEventData axisEventData2 = new AxisEventData(EventSystem.current);
				axisEventData2.moveDir = MoveDirection.Right;
				OnMoveEvent.Invoke(axisEventData2);
			}
			else if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				AxisEventData axisEventData3 = new AxisEventData(EventSystem.current);
				axisEventData3.moveDir = MoveDirection.Up;
				OnMoveEvent.Invoke(axisEventData3);
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				AxisEventData axisEventData4 = new AxisEventData(EventSystem.current);
				axisEventData4.moveDir = MoveDirection.Down;
				OnMoveEvent.Invoke(axisEventData4);
			}
			else if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
			{
				bool flag = Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter);
				bool flag2 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				if (!flag || !flag2)
				{
					OnSubmitEvent.Invoke(eventData, flag);
				}
			}
		}
	}
}
