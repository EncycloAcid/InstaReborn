using System;

namespace UIWidgets.Attributes
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class DataBindEventAttribute : Attribute
	{
		private readonly string[] fields;

		public string[] Fields
		{
			get
			{
				return fields;
			}
		}

		public DataBindEventAttribute(params string[] fields)
		{
			this.fields = fields;
		}
	}
}
