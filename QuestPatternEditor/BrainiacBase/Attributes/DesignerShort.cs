using QuestPatternEditor.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Brainiac.Design.Attributes
{
	[AttributeUsage(AttributeTargets.Property)]
	public class DesignerShort : DesignerProperty
	{
		protected short _min, _max, _steps;
		protected string _units;

		/// <summary>
		/// The units the value is represented in.
		/// </summary>
		public string Units
		{
			get { return Plugin.GetResourceString(_units); }
		}

		/// <summary>
		/// The minimum value of the property.
		/// </summary>
		public short Min
		{
			get { return _min; }
		}

		/// <summary>
		/// The maximum value of the property.
		/// </summary>
		public short Max
		{
			get { return _max; }
		}

		/// <summary>
		/// The minimum value added or substracted when changing the property's value.
		/// </summary>
		public short Steps
		{
			get { return _steps; }
		}

		/// <summary>
		/// Creates a new designer attribute for handling an integer value.
		/// </summary>
		/// <param name="displayName">The name shown on the node and in the property editor for the property.</param>
		/// <param name="description">The description shown in the property editor for the property.</param>
		/// <param name="category">The category shown in the property editor for the property.</param>
		/// <param name="displayMode">Defines how the property is visualised in the editor.</param>
		/// <param name="displayOrder">Defines the order the properties will be sorted in when shown in the property grid. Lower come first.</param>
		/// <param name="flags">Defines the designer flags stored for the property.</param>
		/// <param name="min">The minimum value of the property.</param>
		/// <param name="max">The maximum value of the property.</param>
		/// <param name="steps">The minimum value added or substracted when changing the property's value.</param>
		/// <param name="units">The units the value is represented in.</param>
		public DesignerShort(string displayName, string description, string category, DisplayMode displayMode, int displayOrder, DesignerFlags flags, short min, short max, short steps, string units) : base(displayName, description, category, displayMode, displayOrder, flags, new EditorType[] { new EditorType("EditorValue", typeof(DesignerNumberEditor)) })
		{
			_min = min;
			_max = max;
			_steps = steps;
			_units = units;
		}

		public override string GetDisplayValue(object obj)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}", (short)obj);
		}

		public override string GetExportValue(object obj)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}", (short)obj);
		}

		public override object FromStringValue(Type type, string str)
		{
			if (type != typeof(short))
				throw new Exception(Resources.ExceptionDesignerAttributeInvalidType);

			short result;
			if (short.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out result))
				return result;

			throw new Exception(string.Format(Resources.ExceptionDesignerAttributeIllegalIntegerValue, str));
		}
	}
}
