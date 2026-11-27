using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[ExecuteInEditMode]
	public class MultipleConnector : ConnectorBase
	{
		[SerializeField]
		[FormerlySerializedAs("connectorLines")]
		protected List<ConnectorLine> ConnectorLines;

		protected ObservableList<ConnectorLine> lines;

		protected List<TransformListener> listeners = new List<TransformListener>();

		public ObservableList<ConnectorLine> Lines
		{
			get
			{
				if (lines == null)
				{
					lines = ((ConnectorLines == null) ? new ObservableList<ConnectorLine>() : new ObservableList<ConnectorLine>(ConnectorLines));
					lines.OnChange += LinesChanged;
				}
				return lines;
			}
			set
			{
				if (lines != null)
				{
					lines.OnChange -= LinesChanged;
				}
				lines = value;
				if (lines != null)
				{
					lines.OnChange += LinesChanged;
				}
				LinesChanged();
			}
		}

		protected override void Init()
		{
			base.Init();
			if (lines != null)
			{
				lines.OnChange -= LinesChanged;
			}
			if (lines == null)
			{
				lines = ((ConnectorLines == null) ? new ObservableList<ConnectorLine>() : new ObservableList<ConnectorLine>(ConnectorLines));
			}
			lines.OnChange += LinesChanged;
			LinesChanged();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			LinesChanged();
		}

		protected override void OnDestroy()
		{
			RemoveListeners();
			base.OnDestroy();
		}

		protected virtual void LinesChanged()
		{
			RemoveListeners();
			AddListeners();
			SetVerticesDirty();
		}

		protected virtual void RemoveListeners()
		{
			listeners.ForEach((TransformListener x) =>
			{
				if (x != null)
				{
					x.OnTransformChanged.RemoveListener(SetVerticesDirty);
				}
			});
			listeners.Clear();
		}

		protected virtual void AddListeners()
		{
			Lines.ForEach((ConnectorLine x) =>
			{
				if (x.Target != null)
				{
					TransformListener orAddComponent = Utilites.GetOrAddComponent<TransformListener>(x.Target);
					orAddComponent.OnTransformChanged.AddListener(SetVerticesDirty);
					listeners.Add(orAddComponent);
				}
			});
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			int num = 0;
			vh.Clear();
			foreach (ConnectorLine item in (IEnumerable<ConnectorLine>)Lines)
			{
				num += AddLine(base.rectTransform, item, vh, num);
			}
		}
	}
}
