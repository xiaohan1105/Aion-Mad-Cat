
namespace Brainiac.Design.Attributes
{
    partial class DesignerNullableNumberEditor
    {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.numericUpDown = new System.Windows.Forms.NumericUpDown();
            this.unitLabel = new System.Windows.Forms.Label();
            this.cbIsNull = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown
            // 
            this.numericUpDown.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDown.Location = new System.Drawing.Point(3, 4);
            this.numericUpDown.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDown.Name = "numericUpDown";
            this.numericUpDown.Size = new System.Drawing.Size(160, 22);
            this.numericUpDown.TabIndex = 0;
            this.numericUpDown.ValueChanged += new System.EventHandler(this.numericUpDown_ValueChanged);
            // 
            // unitLabel
            // 
            this.unitLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.unitLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unitLabel.Location = new System.Drawing.Point(190, 7);
            this.unitLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.unitLabel.Name = "unitLabel";
            this.unitLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.unitLabel.Size = new System.Drawing.Size(78, 16);
            this.unitLabel.TabIndex = 1;
            this.unitLabel.Text = "unit";
            this.unitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbIsNull
            // 
            this.cbIsNull.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.cbIsNull.Location = new System.Drawing.Point(170, 7);
            this.cbIsNull.Name = "cbIsNull";
            this.cbIsNull.Size = new System.Drawing.Size(18, 17);
            this.cbIsNull.TabIndex = 1;
            this.cbIsNull.CheckedChanged += new System.EventHandler(this.nulleable_ValueChanged);
            this.cbIsNull.UseVisualStyleBackColor = true;
            // 
            // DesignerNullableNumberEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.Controls.Add(this.cbIsNull);
            this.Controls.Add(this.unitLabel);
            this.Controls.Add(this.numericUpDown);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "DesignerNullableNumberEditor";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.NumericUpDown numericUpDown;
		private System.Windows.Forms.Label unitLabel;
        private System.Windows.Forms.CheckBox cbIsNull;
    }
}
