using System.Collections;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class Switch : Selectable, ISubmitHandler, IPointerClickHandler, IStylable, IEventSystemHandler
	{
		[SerializeField]
		protected bool isOn;

		[SerializeField]
		protected SwitchGroup Group;

		[SerializeField]
		protected SwitchDirection direction;

		[SerializeField]
		public RectTransform Mark;

		[SerializeField]
		public Graphic MarkGraphic;

		[SerializeField]
		public Graphic Background;

		[SerializeField]
		private Color markOnColor = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private Color markOffColor = new Color(1f, 215f / 255f, 115f / 255f, 1f);

		[SerializeField]
		private Color backgroundOnColor = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private Color backgroundOffColor = new Color(1f, 215f / 255f, 115f / 255f, 1f);

		[SerializeField]
		public float AnimationDuration = 0.3f;

		[SerializeField]
		public bool UnscaledTime;

		[SerializeField]
		[DataBindEvent(new string[] { "IsOn" })]
		public SwitchEvent OnValueChanged = new SwitchEvent();

		protected IEnumerator CurrentCoroutine;

		[DataBindField]
		public virtual bool IsOn
		{
			get
			{
				return isOn;
			}
			set
			{
				if (isOn != value)
				{
					isOn = value;
					if (Group != null && (isOn || (!Group.AnySwitchesOn() && !Group.AllowSwitchOff)))
					{
						isOn = true;
						Group.NotifySwitchOn(this);
					}
					Changed();
				}
			}
		}

		public virtual SwitchGroup SwitchGroup
		{
			get
			{
				return Group;
			}
			set
			{
				if (Group != null)
				{
					Group.UnregisterSwitch(this);
				}
				Group = value;
				if (Group != null)
				{
					Group.RegisterSwitch(this);
					if (IsOn)
					{
						Group.NotifySwitchOn(this);
					}
				}
			}
		}

		public SwitchDirection Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
				SetMarkPosition(false);
			}
		}

		public Color MarkOnColor
		{
			get
			{
				return markOnColor;
			}
			set
			{
				markOnColor = value;
				SetMarkColor();
			}
		}

		public Color MarkOffColor
		{
			get
			{
				return markOffColor;
			}
			set
			{
				markOffColor = value;
				SetMarkColor();
			}
		}

		public Color BackgroundOnColor
		{
			get
			{
				return backgroundOnColor;
			}
			set
			{
				backgroundOnColor = value;
				SetBackgroundColor();
			}
		}

		public Color BackgroundOffColor
		{
			get
			{
				return backgroundOffColor;
			}
			set
			{
				backgroundOffColor = value;
				SetBackgroundColor();
			}
		}

		public void SetStatus(bool value)
		{
			if (isOn != value)
			{
				isOn = value;
				if (Group != null && (isOn || (!Group.AnySwitchesOn() && !Group.AllowSwitchOff)))
				{
					isOn = true;
					Group.NotifySwitchOn(this);
				}
				SetMarkPosition();
				SetBackgroundColor();
				SetMarkColor();
			}
		}

		protected override void Awake()
		{
			base.Awake();
			SwitchGroup = Group;
		}

		protected virtual void Changed()
		{
			SetMarkPosition();
			SetBackgroundColor();
			SetMarkColor();
			OnValueChanged.Invoke(IsOn);
		}

		protected virtual void SetMarkPosition(bool animate = true)
		{
			if (CurrentCoroutine != null)
			{
				StopCoroutine(CurrentCoroutine);
				CurrentCoroutine = null;
			}
			if (animate)
			{
				CurrentCoroutine = AnimateSwitch(IsOn, AnimationDuration);
				StartCoroutine(CurrentCoroutine);
			}
			else
			{
				SetMarkPosition(GetPosition(IsOn));
			}
		}

		protected virtual IEnumerator AnimateSwitch(bool state, float time)
		{
			SetMarkPosition(GetPosition(!IsOn));
			float prev_position = GetPosition(!IsOn);
			float next_position = GetPosition(IsOn);
			float end_time = GetTime() + time;
			while (GetTime() <= end_time)
			{
				float distance = 1f - (end_time - GetTime()) / time;
				float pos = Mathf.Lerp(prev_position, next_position, distance);
				SetMarkPosition(pos);
				yield return null;
			}
			SetMarkPosition(GetPosition(IsOn));
		}

		protected float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		protected virtual void SetMarkPosition(float position)
		{
			if (!(Mark == null))
			{
				if (IsHorizontal())
				{
					Mark.anchorMin = new Vector2(position, Mark.anchorMin.y);
					Mark.anchorMax = new Vector2(position, Mark.anchorMax.y);
					Mark.pivot = new Vector2(position, Mark.pivot.y);
				}
				else
				{
					Mark.anchorMin = new Vector2(Mark.anchorMin.x, position);
					Mark.anchorMax = new Vector2(Mark.anchorMax.x, position);
					Mark.pivot = new Vector2(Mark.pivot.x, position);
				}
			}
		}

		protected bool IsHorizontal()
		{
			return Direction == SwitchDirection.LeftToRight || Direction == SwitchDirection.RightToLeft;
		}

		protected float GetPosition(bool state)
		{
			switch (Direction)
			{
			case SwitchDirection.LeftToRight:
			case SwitchDirection.BottomToTop:
				return (!state) ? 0f : 1f;
			case SwitchDirection.RightToLeft:
			case SwitchDirection.TopToBottom:
				return (!state) ? 1f : 0f;
			default:
				return 0f;
			}
		}

		protected virtual void SetBackgroundColor()
		{
			if (!(Background == null))
			{
				Background.color = ((!IsOn) ? BackgroundOffColor : BackgroundOnColor);
			}
		}

		protected virtual void SetMarkColor()
		{
			if (!(MarkGraphic == null))
			{
				MarkGraphic.color = ((!IsOn) ? MarkOffColor : MarkOnColor);
			}
		}

		protected virtual void CallChanged()
		{
			if (IsActive() && IsInteractable())
			{
				IsOn = !IsOn;
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			CallChanged();
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				CallChanged();
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.Switch.Border.ApplyTo(GetComponent<Image>());
			style.Switch.BackgroundDefault.ApplyTo(Background as Image);
			if (Mark != null)
			{
				style.Switch.MarkDefault.ApplyTo(Mark.GetComponent<Image>());
			}
			backgroundOnColor = style.Switch.BackgroundOnColor;
			backgroundOffColor = style.Switch.BackgroundOffColor;
			markOnColor = style.Switch.MarkOnColor;
			markOffColor = style.Switch.MarkOffColor;
			SetBackgroundColor();
			SetMarkColor();
			return true;
		}
	}
}
