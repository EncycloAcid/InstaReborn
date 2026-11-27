using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	public class ListViewComponentPool<TComponent, TItem> where TComponent : ListViewItem
	{
		public Transform Container;

		public ListViewBase Owner;

		protected TComponent template;

		protected List<TComponent> Components = new List<TComponent>();

		protected List<TComponent> ComponentsCache = new List<TComponent>();

		public Action<ListViewItem> CallbackAdd;

		public Action<ListViewItem> CallbackRemove;

		protected List<int> DisplayedIndices = new List<int>();

		public TComponent Template
		{
			get
			{
				return template;
			}
			set
			{
				SetTemplate(value);
			}
		}

		public TComponent Find(int index)
		{
			return Components.Find((TComponent x) => x.Index == index);
		}

		public void DisplayedIndicesSet(List<int> newIndices, Action<TComponent> action)
		{
			SetCount(newIndices.Count);
			Components.ForEach((TComponent x, int i) =>
			{
				x.Index = newIndices[i];
				action(x);
				LayoutUtilites.UpdateLayoutsRecursive(x);
			});
			DisplayedIndices.Clear();
			DisplayedIndices.AddRange(newIndices);
			Components.Sort(ComponentsComparer);
			Components.ForEach(SetComponentAsLastSibling);
		}

		public void DisplayedIndicesUpdate(List<int> newIndices, Action<TComponent> action)
		{
			if (DisplayedIndices.SequenceEqual(newIndices))
			{
				return;
			}
			int[] array = newIndices.Except(DisplayedIndices).ToArray();
			if (array.Length > 0)
			{
				Stack<TComponent> components_to_change = new Stack<TComponent>(Components.Where((TComponent x) => !newIndices.Contains(x.Index)));
				int num = array.Length - components_to_change.Count;
				if (num > 0)
				{
					for (int num2 = 0; num2 < num; num2++)
					{
						TComponent val = CreateComponent();
						components_to_change.Push(val);
						Components.Add(val);
					}
				}
				else if (num < 0)
				{
					for (int num3 = num; num3 < 0; num3++)
					{
						TComponent val2 = components_to_change.Pop();
						DeactivateComponent(val2);
						Components.Remove(val2);
						ComponentsCache.Add(val2);
					}
				}
				Owner.Items = Components.Convert((Converter<TComponent, ListViewItem>)((TComponent x) => x));
				array.ForEach((int index) =>
				{
					TComponent val3 = components_to_change.Pop();
					val3.Index = index;
					action(val3);
					LayoutUtilites.UpdateLayoutsRecursive(val3);
				});
			}
			DisplayedIndices.Clear();
			DisplayedIndices.AddRange(newIndices);
			Components.Sort(ComponentsComparer);
			Components.ForEach(SetComponentAsLastSibling);
		}

		public void SetCount(int count)
		{
			Components.RemoveAll(IsNullComponent);
			if (Components.Count != count)
			{
				if (Components.Count < count)
				{
					ComponentsCache.RemoveAll(IsNullComponent);
					Enumerable.Range(0, count - Components.Count).ForEach(AddComponent);
				}
				else
				{
					int count2 = Components.Count - count;
					List<TComponent> range = Components.GetRange(count, count2);
					range.ForEach(DeactivateComponent);
					ComponentsCache.AddRange(range);
					Components.RemoveRange(count, count2);
				}
				Owner.Items = Components.Convert((Converter<TComponent, ListViewItem>)((TComponent x) => x));
			}
		}

		protected virtual void SetTemplate(TComponent newTemplate)
		{
			if (template != null)
			{
				template.gameObject.SetActive(false);
			}
			CallbacksRemove();
			Components.ForEach(DeactivateComponent);
			Components.Clear();
			ComponentsCache.ForEach(DestroyComponent);
			ComponentsCache.Clear();
			template = newTemplate;
			if (newTemplate != null)
			{
				template.Owner = Owner;
				template.gameObject.SetActive(false);
			}
		}

		protected void CallbacksRemove()
		{
			Components.ForEach((TComponent x) =>
			{
				CallbackRemove(x);
			});
		}

		protected bool IsNullComponent(TComponent component)
		{
			return component == null;
		}

		protected TComponent CreateComponent()
		{
			TComponent val;
			if (ComponentsCache.Count > 0)
			{
				val = ComponentsCache[ComponentsCache.Count - 1];
				ComponentsCache.RemoveAt(ComponentsCache.Count - 1);
			}
			else
			{
				val = Compatibility.Instantiate(template);
				val.transform.SetParent(Container, false);
				Utilites.FixInstantiated(template, val);
				val.Owner = Owner;
			}
			val.Index = -2;
			val.transform.SetAsLastSibling();
			val.gameObject.SetActive(true);
			CallbackAdd(val);
			return val;
		}

		protected void AddComponent(int index)
		{
			Components.Add(CreateComponent());
		}

		protected void DeactivateComponent(TComponent component)
		{
			if (component != null)
			{
				CallbackRemove(component);
				component.MovedToCache();
				component.Index = -1;
				component.gameObject.SetActive(false);
			}
		}

		protected void DestroyComponent(TComponent component)
		{
			UnityEngine.Object.Destroy(component.gameObject);
		}

		protected int ComponentsComparer(TComponent x, TComponent y)
		{
			return DisplayedIndices.IndexOf(x.Index).CompareTo(DisplayedIndices.IndexOf(y.Index));
		}

		protected void SetComponentAsLastSibling(Component item)
		{
			item.transform.SetAsLastSibling();
		}

		public void ForEach(Action<TComponent> action)
		{
			Components.ForEach(action);
		}

		public void ForEachAll(Action<TComponent> action)
		{
			Components.ForEach(action);
			ComponentsCache.ForEach(action);
		}

		public void ForEachCache(Action<TComponent> action)
		{
			ComponentsCache.ForEach(action);
		}

		public List<TComponent> List()
		{
			return Components.ToList();
		}
	}
}
