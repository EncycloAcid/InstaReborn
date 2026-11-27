using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[ExecuteInEditMode]
	public class SingleConnector : ConnectorBase
	{
		[SerializeField]
		protected ConnectorLine line;

		protected TransformListener listener;

		public ConnectorLine Line
		{
			get
			{
				return line;
			}
			set
			{
				if (line != null)
				{
					line.OnChange -= LinesChanged;
				}
				line = value;
				if (line != null)
				{
					line.OnChange += LinesChanged;
				}
				LinesChanged();
			}
		}

		protected override void Init()
		{
			base.Init();
			Line = line;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			LinesChanged();
		}

		protected override void OnDestroy()
		{
			RemoveListener();
			base.OnDestroy();
		}

		protected virtual void LinesChanged()
		{
			RemoveListener();
			AddListener();
			SetVerticesDirty();
		}

		protected virtual void RemoveListener()
		{
			if (listener != null)
			{
				listener.OnTransformChanged.RemoveListener(SetVerticesDirty);
			}
		}

		protected virtual void AddListener()
		{
			if (Line != null && Line.Target != null)
			{
				listener = Utilites.GetOrAddComponent<TransformListener>(Line.Target);
				listener.OnTransformChanged.AddListener(SetVerticesDirty);
			}
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			AddLine(base.rectTransform, Line, vh, 0);
		}
	}
}
