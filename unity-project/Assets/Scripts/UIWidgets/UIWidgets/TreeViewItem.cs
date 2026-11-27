using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIWidgets
{
	[Serializable]
	public class TreeViewItem : IObservable, INotifyPropertyChanged
	{
		[SerializeField]
		private Sprite icon;

		[SerializeField]
		private string name;

		[NonSerialized]
		private string localizedName;

		[SerializeField]
		[FormerlySerializedAs("_value")]
		private int itemValue;

		[SerializeField]
		private object tag;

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
				return itemValue;
			}
			set
			{
				itemValue = value;
				Changed("Value");
			}
		}

		public object Tag
		{
			get
			{
				return tag;
			}
			set
			{
				tag = value;
				Changed("Tag");
			}
		}

		public event OnChange OnChange = delegate
		{
		};

		public event PropertyChangedEventHandler PropertyChanged = delegate
		{
		};

		public TreeViewItem(string itemName, Sprite itemIcon = null)
		{
			name = itemName;
			icon = itemIcon;
		}

		protected void Changed(string propertyName)
		{
			this.OnChange();
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
