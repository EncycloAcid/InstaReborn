using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(TransformListener))]
	public abstract class ConnectorBase : MaskableGraphic
	{
		[SerializeField]
		private Sprite sprite;

		private TransformListener currentTransformListener;

		public Sprite Sprite
		{
			get
			{
				return sprite;
			}
			set
			{
				sprite = value;
				SetAllDirty();
			}
		}

		public override Texture mainTexture
		{
			get
			{
				return (!(sprite == null)) ? sprite.texture : Graphic.s_WhiteTexture;
			}
		}

		protected Canvas RootCanvas
		{
			get
			{
				if (base.canvas.isRootCanvas)
				{
					return base.canvas;
				}
				return base.canvas.rootCanvas;
			}
		}

		protected override void Start()
		{
			base.Start();
			Init();
		}

		protected virtual void Init()
		{
			AddSelfListener();
		}

		protected void AddSelfListener()
		{
			if (currentTransformListener == null)
			{
				currentTransformListener = GetComponent<TransformListener>();
			}
			if (currentTransformListener != null)
			{
				currentTransformListener.OnTransformChanged.AddListener(SetVerticesDirty);
			}
		}

		protected void RemoveSelfListener()
		{
			if (currentTransformListener != null)
			{
				currentTransformListener.OnTransformChanged.RemoveListener(SetVerticesDirty);
			}
		}

		protected override void OnDestroy()
		{
			RemoveSelfListener();
			base.OnDestroy();
		}

		protected Vector3 GetPoint(RectTransform currentRectTransform, ConnectorPosition position)
		{
			Rect rect = (((bool)base.canvas && base.canvas.pixelPerfect) ? RectTransformUtility.PixelAdjustRect(currentRectTransform, base.canvas) : currentRectTransform.rect);
			Vector3 vector = ((RootCanvas.renderMode != RenderMode.ScreenSpaceCamera) ? (base.rectTransform.position - currentRectTransform.position) : (RootCanvas.worldCamera.WorldToScreenPoint(base.rectTransform.position) - RootCanvas.worldCamera.WorldToScreenPoint(currentRectTransform.position)));
			rect.x -= vector.x;
			rect.y -= vector.y;
			switch (position)
			{
			case ConnectorPosition.Left:
				rect.y += rect.height / 2f;
				break;
			case ConnectorPosition.Right:
				rect.x += rect.width;
				rect.y += rect.height / 2f;
				break;
			case ConnectorPosition.Top:
				rect.x += rect.width / 2f;
				rect.y += rect.height;
				break;
			case ConnectorPosition.Bottom:
				rect.x += rect.width / 2f;
				break;
			case ConnectorPosition.Center:
				rect.x += rect.width / 2f;
				rect.y += rect.height / 2f;
				break;
			}
			return new Vector3(rect.x, rect.y, 0f);
		}

		public int AddLine(RectTransform source, ConnectorLine line, VertexHelper vh, int index)
		{
			if (line == null || line.Target == null || !line.Target.gameObject.activeInHierarchy)
			{
				return 0;
			}
			Vector3 point = GetPoint(source, line.Start);
			Vector3 point2 = GetPoint(line.Target, line.End);
			return SetPoints(point, point2, line.Thickness, vh, index);
		}

		private int SetPoints(Vector3 point1, Vector3 point2, float width, VertexHelper vh, int index)
		{
			float z = Mathf.Atan2(point2.y - point1.y, point2.x - point1.x) * 180f / (float)Math.PI;
			Quaternion angle = Quaternion.Euler(new Vector3(0f, 0f, z));
			Vector3 point3 = point1 + new Vector3(0f, (0f - width) / 2f);
			Vector3 point4 = point1 + new Vector3(0f, width / 2f);
			Vector3 point5 = point2 + new Vector3(0f, width / 2f);
			Vector3 point6 = point2 + new Vector3(0f, (0f - width) / 2f);
			point3 = RotatePoint(point3, point1, angle);
			point4 = RotatePoint(point4, point1, angle);
			point5 = RotatePoint(point5, point2, angle);
			point6 = RotatePoint(point6, point2, angle);
			Vector4 vector = ((!(Sprite != null)) ? new Vector4(0f, 0f, 1f, 1f) : DataUtility.GetOuterUV(Sprite));
			Color32 color = this.color;
			vh.AddVert(point3, color, new Vector2(vector.x, vector.y));
			vh.AddVert(point4, color, new Vector2(vector.x, vector.w));
			vh.AddVert(point5, color, new Vector2(vector.z, vector.w));
			vh.AddVert(point6, color, new Vector2(vector.z, vector.y));
			vh.AddTriangle(index, index + 1, index + 2);
			vh.AddTriangle(index + 2, index + 3, index);
			return 4;
		}

		private static Vector3 RotatePoint(Vector3 point, Vector3 pivot, Quaternion angle)
		{
			Vector3 vector = angle * (point - pivot);
			return vector + pivot;
		}
	}
}
