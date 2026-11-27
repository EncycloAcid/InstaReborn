using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Sidebar")]
	[DisallowMultipleComponent]
	public class Sidebar : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IEventSystemHandler
	{
		[SerializeField]
		public bool Interactable = true;

		[SerializeField]
		[Tooltip("Requirements: start value should be less than end value; Recommended start value = 0; end value = 1;")]
		public AnimationCurve Curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		[FormerlySerializedAs("Direction")]
		private SidebarAxis direction;

		[SerializeField]
		private SidebarAnimation animationType;

		[SerializeField]
		protected float scaleDownLimit;

		[SerializeField]
		private bool isOpen;

		[SerializeField]
		private bool modal;

		[SerializeField]
		private bool scrollRectSupport;

		[SerializeField]
		public RectTransform Content;

		[SerializeField]
		public bool AnimateWithLayout;

		private LayoutGroup сontentLayout;

		[SerializeField]
		private GameObject optionalHandle;

		[SerializeField]
		public bool UnscaledTime;

		public UnityEvent OnOpen = new UnityEvent();

		public UnityEvent OnClose = new UnityEvent();

		public UnityEvent OnOpeningStarted = new UnityEvent();

		public UnityEvent OnClosingStarted = new UnityEvent();

		private RectTransform sidebarRect;

		protected Dictionary<int, Action> ActionSetOpen;

		protected Dictionary<int, Action> ActionSetClose;

		protected Dictionary<int, Action<Vector2>> ActionDrag;

		protected Dictionary<int, Action> ActionAnimate;

		protected Dictionary<int, Func<float>> ActionOpenState;

		protected Vector2 SidebarPosition;

		protected Vector2 ContentPosition;

		protected Vector2 ContentSize;

		protected Vector2 ContentTopLeftCorner;

		protected List<IEnumerator> Animations = new List<IEnumerator>();

		private bool isInited;

		protected int? ModalKey;

		protected int AnimationsFinished;

		public SidebarAxis Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
				RefreshPosition();
			}
		}

		public SidebarAnimation AnimationType
		{
			get
			{
				return animationType;
			}
			set
			{
				SetAnimation(value);
			}
		}

		public float ScaleDownLimit
		{
			get
			{
				return scaleDownLimit;
			}
			set
			{
				scaleDownLimit = Mathf.Clamp01(value);
			}
		}

		protected int AnimationTypeInt
		{
			get
			{
				return (int)animationType;
			}
		}

		public bool IsOpen
		{
			get
			{
				return isOpen;
			}
			set
			{
				isOpen = value;
				SetModal();
				ResetPosition();
			}
		}

		public bool Modal
		{
			get
			{
				return modal;
			}
			set
			{
				modal = value;
				if (!modal)
				{
					ModalClose();
				}
			}
		}

		public bool ScrollRectSupport
		{
			get
			{
				return scrollRectSupport;
			}
			set
			{
				if (scrollRectSupport)
				{
					GetComponentsInChildren<ScrollRect>().ForEach(RemoveHandleEvents);
				}
				scrollRectSupport = value;
				if (scrollRectSupport)
				{
					GetComponentsInChildren<ScrollRect>().ForEach(AddHandleEvents);
				}
			}
		}

		public bool CanAnimateWithLayout
		{
			get
			{
				return AnimateWithLayout && Content != null && ContentLayout != null;
			}
		}

		protected LayoutGroup ContentLayout
		{
			get
			{
				if (сontentLayout == null)
				{
					сontentLayout = Content.GetComponent<LayoutGroup>();
				}
				return сontentLayout;
			}
		}

		public GameObject OptionalHandle
		{
			get
			{
				return optionalHandle;
			}
			set
			{
				if (optionalHandle != null)
				{
					RemoveHandleEvents(optionalHandle);
				}
				optionalHandle = value;
				if (optionalHandle != null)
				{
					AddHandleEvents(optionalHandle);
				}
			}
		}

		protected RectTransform SidebarRect
		{
			get
			{
				if (sidebarRect == null)
				{
					sidebarRect = base.transform as RectTransform;
				}
				return sidebarRect;
			}
		}

		protected string GetWarning()
		{
			if (Content != null && Content.gameObject == base.gameObject)
			{
				return "Content value cannot not be Sidebar gameobject.";
			}
			Keyframe[] keys = Curve.keys;
			if (keys[0].value >= keys[keys.Length - 1].value)
			{
				return string.Format("Curve requirements: start value (current: {0}) should be less than end value (current: {1}).", keys[0].value, keys[keys.Length - 1].value);
			}
			return string.Empty;
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				InitActions();
				string warning = GetWarning();
				if (!string.IsNullOrEmpty(warning))
				{
					Debug.LogWarning(warning, this);
				}
				RefreshPosition();
				OptionalHandle = optionalHandle;
				ScrollRectSupport = scrollRectSupport;
				ResetPosition();
				if (IsOpen)
				{
					ModalOpen();
				}
			}
		}

		protected void InitActions()
		{
			ActionSetOpen = new Dictionary<int, Action>
			{
				{ 0, OverlaySetOpen },
				{ 1, PushSetOpen },
				{ 2, ScaleDownSetOpen },
				{ 4, SlideAlongSetOpen },
				{ 5, SlideOutSetOpen },
				{ 3, UncoverSetOpen },
				{ 6, ResizeSetOpen },
				{ 7, ScaleDownAndPushSetOpen }
			};
			ActionSetClose = new Dictionary<int, Action>
			{
				{ 0, OverlaySetClose },
				{ 1, PushSetClose },
				{ 2, ScaleDownSetClose },
				{ 4, SlideAlongSetClose },
				{ 5, SlideOutSetClose },
				{ 3, UncoverSetClose },
				{ 6, ResizeSetClose },
				{ 7, ScaleDownAndPushSetClose }
			};
			ActionDrag = new Dictionary<int, Action<Vector2>>
			{
				{ 0, OverlayDrag },
				{ 1, PushDrag },
				{ 2, ScaleDownDrag },
				{ 4, SlideAlongDrag },
				{ 5, SlideOutDrag },
				{ 3, UncoverDrag },
				{ 6, ResizeDrag },
				{ 7, ScaleDownAndPushDrag }
			};
			ActionAnimate = new Dictionary<int, Action>
			{
				{ 0, OverlayAnimate },
				{ 1, PushAnimate },
				{ 2, ScaleDownAnimate },
				{ 4, SlideAlongAnimate },
				{ 5, SlideOutAnimate },
				{ 3, UncoverAnimate },
				{ 6, ResizeAnimate },
				{ 7, ScaleDownAndPushAnimate }
			};
			ActionOpenState = new Dictionary<int, Func<float>>
			{
				{ 0, OverlayOpenState },
				{ 1, PushOpenState },
				{ 2, ScaleDownOpenState },
				{ 4, SlideAlongOpenState },
				{ 5, SlideOutOpenState },
				{ 3, UncoverOpenState },
				{ 6, ResizeOpenState },
				{ 7, ScaleDownAndPushOpenState }
			};
		}

		protected void RefreshPosition()
		{
			SidebarPosition = SidebarRect.anchoredPosition;
			if (Content != null)
			{
				ContentPosition = Content.anchoredPosition;
				ContentSize = Content.rect.size;
				ContentTopLeftCorner = Utilites.GetTopLeftCorner(Content);
			}
		}

		protected void AddScrollRectHandle()
		{
			GetComponentsInChildren<ScrollRect>().ForEach(AddHandleEvents);
		}

		protected void RemoveScrollRectHandle()
		{
			GetComponentsInChildren<ScrollRect>().ForEach(RemoveHandleEvents);
		}

		protected void AddHandleEvents(Component handleComponent)
		{
			AddHandleEvents(handleComponent.gameObject);
		}

		protected void AddHandleEvents(GameObject handleObject)
		{
			SidebarHandle orAddComponent = Utilites.GetOrAddComponent<SidebarHandle>(handleObject);
			orAddComponent.BeginDragEvent.AddListener(OnBeginDrag);
			orAddComponent.DragEvent.AddListener(OnDrag);
			orAddComponent.EndDragEvent.AddListener(OnEndDrag);
		}

		protected void RemoveHandleEvents(Component handleComponent)
		{
			RemoveHandleEvents(handleComponent.gameObject);
		}

		protected void RemoveHandleEvents(GameObject handleObject)
		{
			SidebarHandle component = handleObject.GetComponent<SidebarHandle>();
			if (component != null)
			{
				component.BeginDragEvent.RemoveListener(OnBeginDrag);
				component.DragEvent.RemoveListener(OnDrag);
				component.EndDragEvent.RemoveListener(OnEndDrag);
			}
		}

		protected void StopAnimations()
		{
			Animations.ForEach((IEnumerator x) =>
			{
				StopCoroutine(x);
			});
			Animations.Clear();
			AnimationsFinished = 0;
		}

		protected void StartAnimations()
		{
			Animations.ForEach((IEnumerator x) =>
			{
				StartCoroutine(x);
			});
		}

		protected void SetAnimation(SidebarAnimation anim)
		{
			if (anim != animationType)
			{
				StopAnimations();
				animationType = anim;
				ResetPosition();
			}
		}

		protected void SetModal()
		{
			if (IsOpen)
			{
				ModalOpen();
			}
			else
			{
				ModalClose();
			}
		}

		protected void ModalOpen()
		{
			if (!modal)
			{
				return;
			}
			int? modalKey = ModalKey;
			if (!modalKey.HasValue)
			{
				Transform parent = ((!(Content != null)) ? base.transform.parent : Content.parent);
				ModalKey = ModalHelper.Open(this, null, new Color(1f, 1f, 1f, 0f), Close);
				int? modalKey2 = ModalKey;
				ModalHelper.GetInstance(modalKey2.Value).transform.SetParent(parent, false);
				if (AnimationType != SidebarAnimation.Uncover && AnimationType != SidebarAnimation.SlideAlong && AnimationType != SidebarAnimation.SlideOut)
				{
					base.transform.SetAsLastSibling();
				}
			}
		}

		protected void ModalClose()
		{
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.GetInstance(modalKey2.Value).transform.SetParent(Utilites.FindTopmostCanvas(base.transform), false);
				int? modalKey3 = ModalKey;
				ModalHelper.Close(modalKey3.Value);
				ModalKey = null;
			}
		}

		protected void ResetPosition()
		{
			if (isOpen)
			{
				ActionSetOpen[AnimationTypeInt]();
			}
			else
			{
				ActionSetClose[AnimationTypeInt]();
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (Interactable)
			{
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (Interactable)
			{
				float num = ActionOpenState[AnimationTypeInt]();
				if (num == 0f)
				{
					isOpen = false;
					ResetPosition();
					SetModal();
					OnClose.Invoke();
				}
				else if (num == 1f)
				{
					isOpen = true;
					ResetPosition();
					SetModal();
					OnOpen.Invoke();
				}
				else if (num >= 0.5f)
				{
					isOpen = false;
					Animate();
				}
				else
				{
					isOpen = true;
					Animate();
				}
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (Interactable)
			{
				StopAllCoroutines();
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(SidebarRect, eventData.position, eventData.pressEventCamera, out localPoint);
				Vector2 localPoint2;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(SidebarRect, eventData.position - eventData.delta, eventData.pressEventCamera, out localPoint2);
				Vector2 obj = localPoint - localPoint2;
				ActionDrag[AnimationTypeInt](obj);
			}
		}

		public void Toggle()
		{
			if (IsOpen)
			{
				Close();
			}
			else
			{
				Open();
			}
		}

		public void Open()
		{
			Init();
			if (!IsOpen)
			{
				Animate();
			}
		}

		public void Close()
		{
			Init();
			if (IsOpen)
			{
				Animate();
			}
		}

		public void ForciblyOpen()
		{
			Init();
			ForciblyAnimate(true);
		}

		public void ForciblyClose()
		{
			Init();
			ForciblyAnimate(false);
		}

		protected void ForciblyAnimate(bool shoudBeOpen)
		{
			StopAnimations();
			isOpen = !shoudBeOpen;
			SetModal();
			ActionAnimate[AnimationTypeInt]();
		}

		public void SetOpen()
		{
			Init();
			isOpen = true;
			ResetPosition();
		}

		public void SetClose()
		{
			Init();
			isOpen = false;
			ResetPosition();
		}

		protected bool IsHorizontal()
		{
			return Direction == SidebarAxis.LeftToRight || Direction == SidebarAxis.RightToLeft;
		}

		protected bool IsReverse()
		{
			return Direction == SidebarAxis.RightToLeft || Direction == SidebarAxis.TopToBottom;
		}

		protected void Animate()
		{
			StopAnimations();
			if (IsOpen)
			{
				OnClosingStarted.Invoke();
			}
			else
			{
				OnOpeningStarted.Invoke();
			}
			ActionAnimate[AnimationTypeInt]();
		}

		protected void AnimationEnd()
		{
			AnimationsFinished++;
			if (Animations.Count <= AnimationsFinished)
			{
				Animations.Clear();
				AnimationsFinished = 0;
				isOpen = !isOpen;
				ResetPosition();
				SetModal();
				if (IsOpen)
				{
					OnOpen.Invoke();
				}
				else
				{
					OnClose.Invoke();
				}
			}
		}

		protected float SidebarSize()
		{
			return (!IsHorizontal()) ? SidebarRect.rect.height : SidebarRect.rect.width;
		}

		protected float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		protected float RectOpenState(RectTransform rect, Vector2 position)
		{
			float num = ((!IsHorizontal()) ? (rect.anchoredPosition.y - position.y) : (rect.anchoredPosition.x - position.x));
			int num2 = ((!IsReverse()) ? 1 : (-1));
			return num / (SidebarSize() * (float)num2);
		}

		protected Vector2 RectOpenPosition(RectTransform rect, Vector2 position, float rate = 1f)
		{
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
				return new Vector2(position.x + SidebarSize() * rate, rect.anchoredPosition.y);
			case SidebarAxis.RightToLeft:
				return new Vector2(position.x - SidebarSize() * rate, rect.anchoredPosition.y);
			case SidebarAxis.TopToBottom:
				return new Vector2(rect.anchoredPosition.x, position.y - SidebarSize() * rate);
			case SidebarAxis.BottomToTop:
				return new Vector2(rect.anchoredPosition.x, position.y + SidebarSize() * rate);
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
		}

		protected void SidebarSetOpen()
		{
			SidebarRect.anchoredPosition = RectOpenPosition(SidebarRect, SidebarPosition);
		}

		protected void ContentSetOpen()
		{
			Content.anchoredPosition = RectOpenPosition(Content, ContentPosition);
		}

		protected void SidebarSetClose()
		{
			SidebarRect.anchoredPosition = SidebarPosition;
		}

		protected void ContentSetClose()
		{
			Content.anchoredPosition = ContentPosition;
		}

		protected void RectDrag(RectTransform rect, Vector2 closePosition, Vector2 openPosition, Vector2 delta)
		{
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
			{
				float x2 = Mathf.Clamp(rect.anchoredPosition.x + delta.x, closePosition.x, openPosition.x);
				rect.anchoredPosition = new Vector2(x2, rect.anchoredPosition.y);
				break;
			}
			case SidebarAxis.RightToLeft:
			{
				float x = Mathf.Clamp(rect.anchoredPosition.x + delta.x, openPosition.x, closePosition.x);
				rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
				break;
			}
			case SidebarAxis.TopToBottom:
			{
				float y2 = Mathf.Clamp(rect.anchoredPosition.y + delta.y, openPosition.y, closePosition.y);
				rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y2);
				break;
			}
			case SidebarAxis.BottomToTop:
			{
				float y = Mathf.Clamp(rect.anchoredPosition.y + delta.y, closePosition.y, openPosition.y);
				rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
				break;
			}
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
		}

		protected virtual void ContentScaleDrag(Vector2 delta)
		{
			float f = SidebarStateValue();
			float pos = SidebarSize() - Mathf.Abs(f);
			float num = ContentScale(pos);
			Content.localScale = new Vector3(num, num, 1f);
		}

		protected void SidebarDrag(Vector2 delta)
		{
			RectDrag(SidebarRect, SidebarPosition, RectOpenPosition(SidebarRect, SidebarPosition), delta);
		}

		protected void ContentDrag(Vector2 delta)
		{
			RectDrag(Content, ContentPosition, RectOpenPosition(Content, ContentPosition), delta);
		}

		protected IEnumerator AnimationCoroutine(RectTransform rect, Vector2 endPos, float rectSpeed)
		{
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float size = SidebarSize();
			float start_position = ((!IsHorizontal()) ? rect.anchoredPosition.y : rect.anchoredPosition.x);
			float end_position = ((!IsHorizontal()) ? endPos.y : endPos.x);
			float delta = start_position - end_position;
			float movement = ((!isOpen) ? (size * rectSpeed * (float)((!IsReverse()) ? 1 : (-1)) - delta) : delta);
			float acceleration = ((movement != 0f) ? (size * rectSpeed / movement) : 1f);
			if (rect == SidebarRect)
			{
				acceleration = Mathf.Abs(acceleration);
			}
			int animate_direction = ((!isOpen) ? 1 : (-1));
			if (rect == Content && IsReverse())
			{
				acceleration *= -1f;
			}
			float startTime = GetTime();
			float animation_position;
			do
			{
				animation_position = (GetTime() - startTime) * acceleration;
				float value = Curve.Evaluate(animation_position) * movement * (float)animate_direction;
				rect.anchoredPosition = ((!IsHorizontal()) ? new Vector2(rect.anchoredPosition.x, start_position + value) : new Vector2(start_position + value, rect.anchoredPosition.y));
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}

		protected void OverlaySetOpen()
		{
			SidebarSetOpen();
			ContentSetClose();
		}

		protected void OverlaySetClose()
		{
			SidebarSetClose();
			ContentSetClose();
		}

		protected void OverlayDrag(Vector2 delta)
		{
			SidebarDrag(delta);
		}

		protected void OverlayAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, SidebarPosition, 1f));
			StartAnimations();
		}

		protected float OverlayOpenState()
		{
			return RectOpenState(SidebarRect, SidebarPosition);
		}

		protected void PushSetOpen()
		{
			SidebarSetOpen();
			ContentSetOpen();
		}

		protected void PushSetClose()
		{
			SidebarSetClose();
			ContentSetClose();
		}

		protected void PushDrag(Vector2 delta)
		{
			SidebarDrag(delta);
			ContentDrag(delta);
		}

		protected void PushAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, SidebarPosition, 1f));
			Animations.Add(AnimationCoroutine(Content, ContentPosition, 1f));
			StartAnimations();
		}

		protected float PushOpenState()
		{
			return RectOpenState(SidebarRect, SidebarPosition);
		}

		protected void UncoverSetOpen()
		{
			SidebarSetOpen();
			ContentSetOpen();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void UncoverSetClose()
		{
			SidebarSetOpen();
			ContentSetClose();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void UncoverDrag(Vector2 delta)
		{
			ContentDrag(delta);
		}

		protected void UncoverAnimate()
		{
			Animations.Add(AnimationCoroutine(Content, ContentPosition, 1f));
			StartAnimations();
		}

		protected float UncoverOpenState()
		{
			return RectOpenState(Content, ContentPosition);
		}

		protected float ContentScale()
		{
			return ContentScale(0f);
		}

		protected float ContentScale(float pos)
		{
			float num = ((!IsHorizontal()) ? Content.rect.height : Content.rect.width);
			float t = pos / SidebarSize();
			float a = Mathf.Max(ScaleDownLimit, (num - SidebarSize() * 2f) / num);
			return Mathf.Lerp(a, 1f, t);
		}

		protected void ScaleDownSetOpen()
		{
			SidebarSetOpen();
			ContentSetClose();
			float num = ContentScale();
			Content.localScale = new Vector3(num, num, 1f);
		}

		protected void ScaleDownSetClose()
		{
			SidebarSetClose();
			ContentSetClose();
			Content.localScale = Vector3.one;
		}

		protected void ScaleDownDrag(Vector2 delta)
		{
			SidebarDrag(delta);
			ContentScaleDrag(delta);
		}

		protected void ScaleDownAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, SidebarPosition, 1f));
			Animations.Add(ScaleDownAnimationCoroutine());
			StartAnimations();
		}

		protected IEnumerator ScaleDownAnimationCoroutine()
		{
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float scale_size = ContentScale() - 1f;
			float start_scale = Content.localScale.x;
			float delta = start_scale - 1f;
			float movement = ((!isOpen) ? (scale_size - delta) : delta);
			float acceleration = ((movement != 0f) ? (scale_size / movement) : 1f);
			int animate_direction = ((!isOpen) ? 1 : (-1));
			float start_time = ((!UnscaledTime) ? Time.time : Time.unscaledTime);
			float animation_position;
			do
			{
				animation_position = (((!UnscaledTime) ? Time.time : Time.unscaledTime) - start_time) * acceleration;
				float scale = Curve.Evaluate(animation_position) * movement * (float)animate_direction;
				Content.localScale = new Vector3(start_scale + scale, start_scale + scale, 1f);
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}

		protected float ScaleDownOpenState()
		{
			return RectOpenState(SidebarRect, SidebarPosition);
		}

		protected void SlideAlongSetOpen()
		{
			SidebarSetOpen();
			ContentSetOpen();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void SlideAlongSetClose()
		{
			SidebarRect.anchoredPosition = RectOpenPosition(SidebarRect, SidebarPosition, 0.5f);
			ContentSetClose();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void SlideAlongDrag(Vector2 delta)
		{
			Vector2 closePosition = RectOpenPosition(SidebarRect, SidebarPosition, 0.5f);
			Vector2 openPosition = RectOpenPosition(SidebarRect, SidebarPosition);
			RectDrag(SidebarRect, closePosition, openPosition, delta * 0.5f);
			ContentDrag(delta);
		}

		protected void SlideAlongAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, RectOpenPosition(SidebarRect, SidebarPosition, 0.5f), 0.5f));
			Animations.Add(AnimationCoroutine(Content, ContentPosition, 1f));
			StartAnimations();
		}

		protected float SlideAlongOpenState()
		{
			return RectOpenState(Content, ContentPosition);
		}

		protected void SlideOutSetOpen()
		{
			SidebarSetOpen();
			ContentSetOpen();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void SlideOutSetClose()
		{
			SidebarRect.anchoredPosition = RectOpenPosition(SidebarRect, SidebarPosition, 1.5f);
			ContentSetClose();
			SidebarRect.SetAsFirstSibling();
			if (OptionalHandle != null)
			{
				OptionalHandle.transform.SetAsLastSibling();
			}
		}

		protected void SlideOutDrag(Vector2 delta)
		{
			Vector2 openPosition = RectOpenPosition(SidebarRect, SidebarPosition, 1.5f);
			Vector2 closePosition = RectOpenPosition(SidebarRect, SidebarPosition);
			RectDrag(SidebarRect, closePosition, openPosition, delta * -0.5f);
			ContentDrag(delta);
		}

		protected void SlideOutAnimate()
		{
			float rectSpeed = ((!isOpen) ? (-0.5f) : 0.5f);
			Animations.Add(AnimationCoroutine(SidebarRect, RectOpenPosition(SidebarRect, SidebarPosition, 1.5f), rectSpeed));
			Animations.Add(AnimationCoroutine(Content, ContentPosition, 1f));
			StartAnimations();
		}

		protected float SlideOutOpenState()
		{
			return RectOpenState(Content, ContentPosition);
		}

		protected void ResizeSetOpen()
		{
			SidebarSetOpen();
			if (CanAnimateWithLayout)
			{
				ResizeSetContentLayoutPadding();
			}
			else
			{
				ResizeContentRectTransform();
			}
		}

		protected void ResizeSetClose()
		{
			SidebarSetClose();
			if (CanAnimateWithLayout)
			{
				ResizeSetContentLayoutPadding();
			}
			else
			{
				ResizeContentRectTransform();
			}
		}

		protected void ResizeDrag(Vector2 delta)
		{
			SidebarDrag(delta);
			if (CanAnimateWithLayout)
			{
				ResizeContentLayoutDrag(delta);
			}
			else
			{
				ResizeContentDrag(delta);
			}
		}

		protected void ResizeAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, SidebarPosition, 1f));
			if (CanAnimateWithLayout)
			{
				Animations.Add(ResizeWithLayoutCoroutine());
			}
			else
			{
				Animations.Add(ResizeCoroutine());
				Animations.Add(ResizeMovementCoroutine());
			}
			StartAnimations();
		}

		protected float ResizeOpenState()
		{
			return RectOpenState(SidebarRect, SidebarPosition);
		}

		protected IEnumerator ResizeMovementCoroutine()
		{
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float sidebar_size = SidebarSize();
			Vector2 start_pos = Utilites.GetTopLeftCorner(Content);
			float start_position = ((!IsHorizontal()) ? start_pos.y : start_pos.x);
			float end_position = ((!IsHorizontal()) ? ContentTopLeftCorner.y : ContentTopLeftCorner.x);
			if (!isOpen)
			{
				if (Direction == SidebarAxis.LeftToRight)
				{
					end_position += sidebar_size;
				}
				else if (Direction == SidebarAxis.TopToBottom)
				{
					end_position -= sidebar_size;
				}
			}
			float delta = end_position - start_position;
			float movement = delta;
			float acceleration = ((movement != 0f) ? Mathf.Abs(sidebar_size / movement) : 1f);
			yield return null;
			float startTime = GetTime();
			float animation_position;
			do
			{
				animation_position = (GetTime() - startTime) * acceleration;
				float value = Curve.Evaluate(animation_position) * movement;
				Utilites.SetTopLeftCorner(position: (!IsHorizontal()) ? new Vector2(start_pos.x, start_position + value) : new Vector2(start_position + value, start_pos.y), rect: Content);
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}

		protected IEnumerator ResizeCoroutine()
		{
			RectTransform.Axis axis = ((!IsHorizontal()) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal);
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float sidebar_size = SidebarSize();
			float start_size = ((!IsHorizontal()) ? Content.rect.height : Content.rect.width);
			float end_size = ((!IsHorizontal()) ? ContentSize.y : ContentSize.x);
			if (!isOpen)
			{
				end_size -= sidebar_size;
			}
			float delta = end_size - start_size;
			float movement = delta;
			float acceleration = ((movement != 0f) ? Mathf.Abs(sidebar_size / movement) : 1f);
			yield return null;
			float startTime = GetTime();
			float animation_position;
			do
			{
				animation_position = (GetTime() - startTime) * acceleration;
				float value = Curve.Evaluate(animation_position) * movement;
				Content.SetSizeWithCurrentAnchors(axis, start_size + value);
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}

		protected IEnumerator ResizeWithLayoutCoroutine()
		{
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float sidebar_size = SidebarSize();
			float start_size = GetLayoutPadding();
			float end_size = ((!isOpen) ? sidebar_size : 0f);
			float movement = end_size - start_size;
			float acceleration = ((movement != 0f) ? Mathf.Abs(sidebar_size / movement) : 1f);
			yield return null;
			float startTime = GetTime();
			float animation_position;
			do
			{
				animation_position = (GetTime() - startTime) * acceleration;
				float value = Curve.Evaluate(animation_position) * movement;
				SetLayoutPadding(start_size + value);
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}

		protected float GetLayoutPadding()
		{
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
				return LayoutUtilites.GetPaddingLeft(ContentLayout);
			case SidebarAxis.RightToLeft:
				return LayoutUtilites.GetPaddingRight(ContentLayout);
			case SidebarAxis.TopToBottom:
				return LayoutUtilites.GetPaddingTop(ContentLayout);
			case SidebarAxis.BottomToTop:
				return LayoutUtilites.GetPaddingBottom(ContentLayout);
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
		}

		protected void SetLayoutPadding(float padding)
		{
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
				LayoutUtilites.SetPaddingLeft(ContentLayout, padding);
				break;
			case SidebarAxis.RightToLeft:
				LayoutUtilites.SetPaddingRight(ContentLayout, padding);
				break;
			case SidebarAxis.TopToBottom:
				LayoutUtilites.SetPaddingTop(ContentLayout, padding);
				break;
			case SidebarAxis.BottomToTop:
				LayoutUtilites.SetPaddingBottom(ContentLayout, padding);
				break;
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
		}

		protected void ResizeSetContentLayoutPadding()
		{
			float layoutPadding = ((!isOpen) ? 0f : SidebarSize());
			SetLayoutPadding(layoutPadding);
		}

		protected void ResizeContentRectTransform()
		{
			RectTransform.Axis axis = ((!IsHorizontal()) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal);
			float num = ((!IsHorizontal()) ? ContentSize.y : ContentSize.x);
			if (isOpen)
			{
				num -= SidebarSize();
			}
			Content.SetSizeWithCurrentAnchors(axis, num);
			Vector2 contentTopLeftCorner = ContentTopLeftCorner;
			if (isOpen)
			{
				if (Direction == SidebarAxis.LeftToRight)
				{
					contentTopLeftCorner.x += SidebarSize();
				}
				else if (Direction == SidebarAxis.TopToBottom)
				{
					contentTopLeftCorner.y -= SidebarSize();
				}
			}
			Utilites.SetTopLeftCorner(Content, contentTopLeftCorner);
		}

		protected void ResizeContentLayoutDrag(Vector2 delta)
		{
			float layoutPadding = GetLayoutPadding();
			float num = 0f;
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
				num = layoutPadding + delta.x;
				break;
			case SidebarAxis.RightToLeft:
				num = layoutPadding - delta.x;
				break;
			case SidebarAxis.TopToBottom:
				num = layoutPadding - delta.y;
				break;
			case SidebarAxis.BottomToTop:
				num = layoutPadding + delta.y;
				break;
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
			SetLayoutPadding(Mathf.Clamp(num, 0f, SidebarSize()));
		}

		protected void ResizeContentDrag(Vector2 delta)
		{
			RectTransform.Axis axis = ((!IsHorizontal()) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal);
			float num = ((!IsHorizontal()) ? ContentSize.y : ContentSize.x);
			float num2 = SidebarSize();
			Vector2 topLeftCorner = Utilites.GetTopLeftCorner(Content);
			Vector2 contentTopLeftCorner = ContentTopLeftCorner;
			switch (Direction)
			{
			case SidebarAxis.LeftToRight:
				num = Mathf.Clamp(Content.rect.size.x - delta.x, num - num2, num);
				topLeftCorner.x = Mathf.Clamp(topLeftCorner.x + delta.x, contentTopLeftCorner.x, contentTopLeftCorner.x + num2);
				break;
			case SidebarAxis.RightToLeft:
				num = Mathf.Clamp(Content.rect.size.x + delta.x, num - num2, num);
				break;
			case SidebarAxis.TopToBottom:
				num = Mathf.Clamp(Content.rect.size.y + delta.y, num - num2, num);
				topLeftCorner.y = Mathf.Clamp(topLeftCorner.y + delta.y, contentTopLeftCorner.y - num2, contentTopLeftCorner.y);
				break;
			case SidebarAxis.BottomToTop:
				num = Mathf.Clamp(Content.rect.size.y - delta.y, num - num2, num);
				break;
			default:
				throw new NotSupportedException("Unknown sidebar axis: " + Direction);
			}
			Content.SetSizeWithCurrentAnchors(axis, num);
			Utilites.SetTopLeftCorner(Content, topLeftCorner);
		}

		protected void ScaleDownAndPushSetOpen()
		{
			SidebarSetOpen();
			float num = ContentScale();
			float rate = ScaleDownAndPushRate(num, SidebarSize()) / SidebarSize();
			Content.anchoredPosition = RectOpenPosition(Content, ContentPosition, rate);
			Content.localScale = new Vector3(num, num, 1f);
		}

		protected void ScaleDownAndPushSetClose()
		{
			SidebarSetClose();
			ContentSetClose();
			Content.localScale = Vector3.one;
		}

		protected float ScaleDownAndPushRate(float scale, float sidebarSize)
		{
			float num = ((!IsHorizontal()) ? Content.rect.height : Content.rect.width);
			return sidebarSize - num / 2f * (1f - scale);
		}

		protected float SidebarStateValue()
		{
			float num = ((!IsHorizontal()) ? SidebarRect.anchoredPosition.y : SidebarRect.anchoredPosition.x);
			float num2 = ((!IsHorizontal()) ? SidebarPosition.y : SidebarPosition.x);
			return num - num2;
		}

		protected virtual void ContentScaleAndPushDrag(Vector2 delta)
		{
			float num = SidebarStateValue();
			float num2 = ContentScale(SidebarSize() - Mathf.Abs(num));
			float rate = ScaleDownAndPushRate(num2, num) / SidebarSize();
			Content.anchoredPosition = RectOpenPosition(Content, ContentPosition, rate);
			Content.localScale = new Vector3(num2, num2, 1f);
		}

		protected void ScaleDownAndPushDrag(Vector2 delta)
		{
			SidebarDrag(delta);
			ContentScaleAndPushDrag(delta);
		}

		protected void ScaleDownAndPushAnimate()
		{
			Animations.Add(AnimationCoroutine(SidebarRect, SidebarPosition, 1f));
			Animations.Add(ScaleDownAndPushAnimationCoroutine());
			StartAnimations();
		}

		protected float ScaleDownAndPushOpenState()
		{
			return RectOpenState(SidebarRect, SidebarPosition);
		}

		protected IEnumerator ScaleDownAndPushAnimationCoroutine()
		{
			float animation_length = Curve.keys[Curve.keys.Length - 1].time;
			float scale_size = ContentScale() - 1f;
			float start_scale = Content.localScale.x;
			float delta = start_scale - 1f;
			float movement = ((!isOpen) ? (scale_size - delta) : delta);
			float acceleration = ((movement != 0f) ? (scale_size / movement) : 1f);
			int animate_direction = ((!isOpen) ? 1 : (-1));
			float start_time = ((!UnscaledTime) ? Time.time : Time.unscaledTime);
			float animation_position;
			do
			{
				animation_position = (((!UnscaledTime) ? Time.time : Time.unscaledTime) - start_time) * acceleration;
				float scale = Curve.Evaluate(animation_position) * movement * (float)animate_direction;
				float rate = ScaleDownAndPushRate(start_scale + scale, SidebarStateValue()) / SidebarSize();
				Content.anchoredPosition = RectOpenPosition(Content, ContentPosition, rate);
				Content.localScale = new Vector3(start_scale + scale, start_scale + scale, 1f);
				yield return null;
			}
			while (animation_position < animation_length);
			AnimationEnd();
		}
	}
}
