using QuestPatternEditor.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Brainiac.Design.Attributes
{
	[AttributeUsage(AttributeTargets.Property)]
	public class DesignerUShort : DesignerProperty
	{
		protected ushort _min, _max, _steps;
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
		public ushort Min
		{
			get { return _min; }
		}

		/// <summary>
		/// The maximum value of the property.
		/// </summary>
		public ushort Max
		{
			get { return _max; }
		}

		/// <summary>
		/// The minimum value added or substracted when changing the property's value.
		/// </summary>
		public ushort Steps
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
		public DesignerUShort(string displayName, string description, string category, DisplayMode displayMode, int displayOrder, DesignerFlags flags, ushort min, ushort max, ushort steps, string units) : base(displayName, description, category, displayMode, displayOrder, flags, new EditorType[] { new EditorType("EditorValue", typeof(DesignerNumberEditor)) })
		{
			_min = min;
			_max = max;
			_steps = steps;
			_units = units;
		}

		public override string GetDisplayValue(object obj)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}", (ushort)obj);
		}

		public override string GetExportValue(object obj)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}", (ushort)obj);
		}

		public override object FromStringValue(Type type, string str)
		{
			if (type != typeof(ushort))
				throw new Exception(Resources.ExceptionDesignerAttributeInvalidType);

			ushort result;
			if (ushort.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out result))
				return result;

			throw new Exception(string.Format(Resources.ExceptionDesignerAttributeIllegalIntegerValue, str));
		}
	}
}
