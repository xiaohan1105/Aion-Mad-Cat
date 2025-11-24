using Brainiac.Design.FlexibleProperties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Brainiac.Design.Attributes
{
    public partial class DesignerNullableNumberEditor : Brainiac.Design.Attributes.DesignerPropertyEditor
    {
		private decimal recValue;
        public DesignerNullableNumberEditor()
        {
            InitializeComponent();
        }
		public override void SetProperty(DesignerPropertyInfo property, object obj)
		{
			base.SetProperty(property, obj);

            if (property.Attribute is DesignerNulleableInteger)
            {
				DesignerNulleableInteger intAtt = property.Attribute as DesignerNulleableInteger;
				if (intAtt != null)
				{
					numericUpDown.DecimalPlaces = 0;
					numericUpDown.Minimum = (decimal)intAtt.Min;
					numericUpDown.Maximum = (decimal)intAtt.Max;
					numericUpDown.Increment = (decimal)intAtt.Steps;

					var val = property.Property.GetValue(obj, null);
					if (val != null)
						numericUpDown.Value = (decimal)val;
					else
						numericUpDown.Value = decimal.Zero;

					cbIsNull.Checked = val == null;

					unitLabel.Text = intAtt.Units;
				}
			}
			if (property.Attribute is DesignerNulleableShort)
			{
				DesignerNulleableShort shortAtt = property.Attribute as DesignerNulleableShort;
				if (shortAtt != null)
				{
					numericUpDown.DecimalPlaces = 0;
					numericUpDown.Minimum = (decimal)shortAtt.Min;
					numericUpDown.Maximum = (decimal)shortAtt.Max;
					numericUpDown.Increment = (decimal)shortAtt.Steps;

					var val = property.Property.GetValue(obj, null);
					if (val != null)
						numericUpDown.Value = (decimal)val;
					else
						numericUpDown.Value = decimal.Zero;

					cbIsNull.Checked = val == null;

					unitLabel.Text = shortAtt.Units;
				}
			}
			if (property.Attribute is DesignerNulleableByte)
			{
				DesignerNulleableByte byteAtt = property.Attribute as DesignerNulleableByte;
				if (byteAtt != null)
				{
					numericUpDown.DecimalPlaces = 0;
					numericUpDown.Minimum = (decimal)byteAtt.Min;
					numericUpDown.Maximum = (decimal)byteAtt.Max;
					numericUpDown.Increment = (decimal)byteAtt.Steps;

					var val = property.Property.GetValue(obj, null);
					if (val != null)
						numericUpDown.Value = (decimal)val;
					else
						numericUpDown.Value = decimal.Zero;

					cbIsNull.Checked = val == null;

					unitLabel.Text = byteAtt.Units;
				}
			}
		}

		public override void ReadOnly()
		{
			base.ReadOnly();

			numericUpDown.Enabled = false;
		}

		private void numericUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (!_valueWasAssigned)
				return;
			if (_property.Attribute is DesignerNulleableInteger)
            {
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (int?)numericUpDown.Value, null);
			}
			if (_property.Attribute is DesignerNulleableShort)
            {
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (short?)numericUpDown.Value, null);
			}
			if (_property.Attribute is DesignerNulleableByte)
            {
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (byte?)numericUpDown.Value, null);
			}


			OnValueChanged();
		}

		private void nulleable_ValueChanged(object sender, EventArgs e)
		{
			if (!_valueWasAssigned)
				return;
			if (_property.Attribute is DesignerNulleableInteger)
			{
                if (cbIsNull.Checked)
                {
					recValue = numericUpDown.Value;
					numericUpDown.Value = 0;
				}
                else
                {
					numericUpDown.Value = recValue;
				}
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (int?)numericUpDown.Value, null);
			}
			if (_property.Attribute is DesignerNulleableShort)
			{
				if (cbIsNull.Checked)
				{
					recValue = numericUpDown.Value;
					numericUpDown.Value = 0;
				}
				else
				{
					numericUpDown.Value = recValue;
				}
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (short?)numericUpDown.Value, null);
			}
			if (_property.Attribute is DesignerNulleableByte)
			{
				if (cbIsNull.Checked)
				{
					recValue = numericUpDown.Value;
					numericUpDown.Value = 0;
				}
				else
				{
					numericUpDown.Value = recValue;
				}
				_property.Property.SetValue(_object, cbIsNull.Checked ? null : (byte?)numericUpDown.Value, null);
			}


			OnValueChanged();
		}
	}
}
