using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIWidgets
{
	[Serializable]
	public class ListViewIconsItemDescription : INotifyPropertyChanged
	{
		[SerializeField]
		[FormerlySerializedAs("Icon")]
		private Sprite icon;

		[SerializeField]
		[FormerlySerializedAs("Name")]
		private string name;

		[NonSerialized]
		private string localizedName;

		[SerializeField]
		[FormerlySerializedAs("Value")]
		private int val;

		public Sprite Icon
		{
			get
			{
				return icon;
			}
			set
			{
				icon = value;
				Changed("Icon");
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
				Changed("Name");
			}
		}

		public string LocalizedName
		{
			get
			{
				return localizedName;
			}
			set
			{
				localizedName = value;
				Changed("LocalizedName");
			}
		}

		public int Value
		{
			get
			{
				return val;
			}
			set
			{
				val = value;
				Changed("Value");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged = delegate
		{
		};

		protected void Changed(string propertyName)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
