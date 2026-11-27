using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(Selectable))]
	[ExecuteInEditMode]
	public class SelectableHelper : UIBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IEventSystemHandler
	{
		public enum SelectionState
		{
			Normal = 0,
			Highlighted = 1,
			Pressed = 2,
			Disabled = 3
		}

		[SerializeField]
		private Selectable.Transition transition = Selectable.Transition.ColorTint;

		[SerializeField]
		private ColorBlock colors = ColorBlock.defaultColorBlock;

		[SerializeField]
		private SpriteState spriteState;

		[SerializeField]
		private AnimationTriggers animationTriggers = new AnimationTriggers();

		[SerializeField]
		private Graphic targetGraphic;

		private SelectionState currentSelectionState;

		private Selectable parent;

		private bool isPointerInside;

		private bool isPointerDown;

		private bool hasSelection;

		public Selectable.Transition Transition
		{
			get
			{
				return transition;
			}
			set
			{
				if (transition != value)
				{
					transition = value;
					OnSetProperty();
				}
			}
		}

		public ColorBlock Colors
		{
			get
			{
				return colors;
			}
			set
			{
				if (!colors.Equals(value))
				{
					colors = value;
					OnSetProperty();
				}
			}
		}

		public SpriteState SpriteState
		{
			get
			{
				return spriteState;
			}
			set
			{
				if (!spriteState.Equals(value))
				{
					spriteState = value;
					OnSetProperty();
				}
			}
		}

		public AnimationTriggers AnimationTriggers
		{
			get
			{
				return animationTriggers;
			}
			set
			{
				animationTriggers = value;
				OnSetProperty();
			}
		}

		public Graphic TargetGraphic
		{
			get
			{
				return targetGraphic;
			}
			set
			{
				targetGraphic = value;
				OnSetProperty();
			}
		}

		protected Selectable Parent
		{
			get
			{
				if (parent == null)
				{
					parent = GetComponent<Selectable>();
				}
				return parent;
			}
		}

		public bool Interactable
		{
			get
			{
				return Parent != null && Parent.IsInteractable();
			}
		}

		public Image Image
		{
			get
			{
				return TargetGraphic as Image;
			}
			set
			{
				TargetGraphic = value;
			}
		}

		public Animator Animator
		{
			get
			{
				return GetComponent<Animator>();
			}
		}

		public SelectionState CurrentSelectionState
		{
			get
			{
				return currentSelectionState;
			}
		}

		protected override void Awake()
		{
			if (TargetGraphic == null)
			{
				TargetGraphic = GetComponent<Graphic>();
			}
		}

		public virtual bool IsInteractable()
		{
			return Interactable;
		}

		protected override void OnDidApplyAnimationProperties()
		{
			OnSetProperty();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			currentSelectionState = (hasSelection ? SelectionState.Highlighted : SelectionState.Normal);
			TransitionToSelectionState(true);
		}

		private void OnSetProperty()
		{
			TransitionToSelectionState(false);
		}

		protected override void OnDisable()
		{
			InstantClearState();
			base.OnDisable();
		}

		protected virtual void InstantClearState()
		{
			string normalTrigger = AnimationTriggers.normalTrigger;
			isPointerInside = false;
			isPointerDown = false;
			hasSelection = false;
			switch (Transition)
			{
			case Selectable.Transition.ColorTint:
				ColorChange(Color.white, true);
				break;
			case Selectable.Transition.SpriteSwap:
				SpriteChange(null);
				break;
			case Selectable.Transition.Animation:
				AnimationChange(normalTrigger);
				break;
			}
		}

		protected virtual void DoStateTransition(SelectionState state, bool instant)
		{
			if (base.gameObject.activeInHierarchy)
			{
				switch (Transition)
				{
				case Selectable.Transition.ColorTint:
					TransitionColor(state, instant);
					break;
				case Selectable.Transition.SpriteSwap:
					TransitionSprite(state, instant);
					break;
				case Selectable.Transition.Animation:
					TransitionAnimation(state, instant);
					break;
				}
			}
		}

		protected void TransitionColor(SelectionState state, bool instant)
		{
			Color color;
			switch (state)
			{
			case SelectionState.Normal:
				color = Colors.normalColor;
				break;
			case SelectionState.Highlighted:
				color = Colors.highlightedColor;
				break;
			case SelectionState.Pressed:
				color = Colors.pressedColor;
				break;
			case SelectionState.Disabled:
				color = Colors.disabledColor;
				break;
			default:
				color = Color.black;
				break;
			}
			ColorChange(color * Colors.colorMultiplier, instant);
		}

		protected void ColorChange(Color targetColor, bool instant)
		{
			if (!(TargetGraphic == null))
			{
				TargetGraphic.CrossFadeColor(targetColor, (!instant) ? Colors.fadeDuration : 0f, true, true);
			}
		}

		protected virtual void TransitionSprite(SelectionState state, bool instant)
		{
			switch (state)
			{
			case SelectionState.Normal:
				SpriteChange(null);
				break;
			case SelectionState.Highlighted:
				SpriteChange(SpriteState.highlightedSprite);
				break;
			case SelectionState.Pressed:
				SpriteChange(SpriteState.pressedSprite);
				break;
			case SelectionState.Disabled:
				SpriteChange(SpriteState.disabledSprite);
				break;
			default:
				SpriteChange(null);
				break;
			}
		}

		protected void SpriteChange(Sprite newSprite)
		{
			if (!(Image == null))
			{
				Image.overrideSprite = newSprite;
			}
		}

		protected virtual void TransitionAnimation(SelectionState state, bool instant)
		{
			switch (state)
			{
			case SelectionState.Normal:
				AnimationChange(AnimationTriggers.normalTrigger);
				break;
			case SelectionState.Highlighted:
				AnimationChange(AnimationTriggers.highlightedTrigger);
				break;
			case SelectionState.Pressed:
				AnimationChange(AnimationTriggers.pressedTrigger);
				break;
			case SelectionState.Disabled:
				AnimationChange(AnimationTriggers.disabledTrigger);
				break;
			default:
				AnimationChange(string.Empty);
				break;
			}
		}

		protected void AnimationChange(string triggername)
		{
			if (!(Animator == null) && Animator.isActiveAndEnabled && !(Animator.runtimeAnimatorController == null) && !string.IsNullOrEmpty(triggername))
			{
				Animator.ResetTrigger(AnimationTriggers.normalTrigger);
				Animator.ResetTrigger(AnimationTriggers.pressedTrigger);
				Animator.ResetTrigger(AnimationTriggers.highlightedTrigger);
				Animator.ResetTrigger(AnimationTriggers.disabledTrigger);
				Animator.SetTrigger(triggername);
			}
		}

		protected bool IsHighlighted(BaseEventData eventData)
		{
			if (!IsActive())
			{
				return false;
			}
			if (IsPressed())
			{
				return false;
			}
			bool flag = hasSelection;
			PointerEventData pointerEventData = eventData as PointerEventData;
			if (pointerEventData != null)
			{
				return flag | ((isPointerDown && !isPointerInside && pointerEventData.pointerPress == base.gameObject) || (!isPointerDown && isPointerInside && pointerEventData.pointerPress == base.gameObject) || (!isPointerDown && isPointerInside && pointerEventData.pointerPress == null));
			}
			return flag | isPointerInside;
		}

		protected bool IsPressed()
		{
			if (!IsActive())
			{
				return false;
			}
			return isPointerInside && isPointerDown;
		}

		protected void UpdateSelectionState(BaseEventData eventData)
		{
			if (IsPressed())
			{
				currentSelectionState = SelectionState.Pressed;
			}
			else if (IsHighlighted(eventData))
			{
				currentSelectionState = SelectionState.Highlighted;
			}
			else
			{
				currentSelectionState = SelectionState.Normal;
			}
		}

		private void EvaluateAndTransitionToSelectionState(BaseEventData eventData)
		{
			if (IsActive())
			{
				UpdateSelectionState(eventData);
				TransitionToSelectionState(false);
			}
		}

		private void TransitionToSelectionState(bool instant)
		{
			SelectionState state = ((!IsActive() || IsInteractable()) ? currentSelectionState : SelectionState.Disabled);
			DoStateTransition(state, instant);
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				isPointerDown = true;
				EvaluateAndTransitionToSelectionState(eventData);
			}
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				isPointerDown = false;
				EvaluateAndTransitionToSelectionState(eventData);
			}
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			isPointerInside = true;
			EvaluateAndTransitionToSelectionState(eventData);
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
			isPointerInside = false;
			EvaluateAndTransitionToSelectionState(eventData);
		}

		public virtual void OnSelect(BaseEventData eventData)
		{
			hasSelection = true;
			EvaluateAndTransitionToSelectionState(eventData);
		}

		public virtual void OnDeselect(BaseEventData eventData)
		{
			hasSelection = false;
			EvaluateAndTransitionToSelectionState(eventData);
		}
	}
}
