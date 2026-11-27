using System;
using System.ComponentModel;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class ConnectorLine : INotifyPropertyChanged
	{
		[SerializeField]
		private ConnectorPosition start = ConnectorPosition.Right;

		[SerializeField]
		private RectTransform target;

		[SerializeField]
		private ConnectorPosition end = ConnectorPosition.Left;

		[SerializeField]
		private ConnectorArrow arrow;

		[SerializeField]
		private ConnectorType type;

		[SerializeField]
		private float thickness = 1f;

		public ConnectorPosition Start
		{
			get
			{
				return start;
			}
			set
			{
				start = value;
				Changed("Start");
			}
		}

		public RectTransform Target
		{
			get
			{
				return target;
			}
			set
			{
				target = value;
				Changed("Target");
			}
		}

		public ConnectorPosition End
		{
			get
			{
				return end;
			}
			set
			{
				end = value;
				Changed("End");
			}
		}

		public ConnectorArrow Arrow
		{
			get
			{
				return arrow;
			}
			set
			{
				arrow = value;
				Changed("Arrow");
			}
		}

		public ConnectorType Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
				Changed("Type");
			}
		}

		public float Thickness
		{
			get
			{
				return thickness;
			}
			set
			{
				thickness = value;
				Changed("Thickness");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged = delegate
		{
		};

		public event OnChange OnChange = delegate
		{
		};

		protected void Changed(string propertyName)
		{
			this.OnChange();
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
