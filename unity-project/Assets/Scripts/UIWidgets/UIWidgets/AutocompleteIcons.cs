namespace UIWidgets
{
	public class AutocompleteIcons : AutocompleteCustom<ListViewIconsItemDescription, ListViewIconsItemComponent, ListViewIcons>
	{
		public override bool Startswith(ListViewIconsItemDescription value)
		{
			if (CaseSensitive)
			{
				return value.Name.StartsWith(Query) || (value.LocalizedName != null && value.LocalizedName.StartsWith(Query));
			}
			return value.Name.ToLower().StartsWith(Query.ToLower()) || (value.LocalizedName != null && value.LocalizedName.ToLower().StartsWith(Query.ToLower()));
		}

		public override bool Contains(ListViewIconsItemDescription value)
		{
			if (CaseSensitive)
			{
				return value.Name.Contains(Query) || (value.LocalizedName != null && value.LocalizedName.Contains(Query));
			}
			return value.Name.ToLower().Contains(Query.ToLower()) || (value.LocalizedName != null && value.LocalizedName.ToLower().Contains(Query.ToLower()));
		}

		protected override string GetStringValue(ListViewIconsItemDescription value)
		{
			return value.LocalizedName ?? value.Name;
		}
	}
}
