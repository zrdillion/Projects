namespace Program6
{
    partial class ShapeForm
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
            this.shapePanel = new System.Windows.Forms.Panel();
            this.buttonGroupBox = new System.Windows.Forms.GroupBox();
            this.triangleButton = new System.Windows.Forms.RadioButton();
            this.circleButton = new System.Windows.Forms.RadioButton();
            this.squareButton = new System.Windows.Forms.RadioButton();
            this.optionsBox = new System.Windows.Forms.GroupBox();
            this.outlineCheckBox = new System.Windows.Forms.CheckBox();
            this.snapCheckBox = new System.Windows.Forms.CheckBox();
            this.gravityCheckBox = new System.Windows.Forms.CheckBox();
            this.buttonGroupBox.SuspendLayout();
            this.optionsBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // shapePanel
            // 
            this.shapePanel.BackColor = System.Drawing.Color.Gray;
            this.shapePanel.Location = new System.Drawing.Point(132, 12);
            this.shapePanel.Name = "shapePanel";
            this.shapePanel.Size = new System.Drawing.Size(640, 360);
            this.shapePanel.TabIndex = 0;
            this.shapePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.shapePanel_Paint);
            this.shapePanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.shapePanel_MouseDown);
            this.shapePanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.shapePanel_MouseMove);
            this.shapePanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.shapePanel_MouseUp);
            // 
            // buttonGroupBox
            // 
            this.buttonGroupBox.Controls.Add(this.triangleButton);
            this.buttonGroupBox.Controls.Add(this.circleButton);
            this.buttonGroupBox.Controls.Add(this.squareButton);
            this.buttonGroupBox.Location = new System.Drawing.Point(12, 12);
            this.buttonGroupBox.Name = "buttonGroupBox";
            this.buttonGroupBox.Size = new System.Drawing.Size(98, 165);
            this.buttonGroupBox.TabIndex = 1;
            this.buttonGroupBox.TabStop = false;
            this.buttonGroupBox.Text = "Pick A Shape";
            // 
            // triangleButton
            // 
            this.triangleButton.AutoSize = true;
            this.triangleButton.Location = new System.Drawing.Point(6, 65);
            this.triangleButton.Name = "triangleButton";
            this.triangleButton.Size = new System.Drawing.Size(63, 17);
            this.triangleButton.TabIndex = 2;
            this.triangleButton.TabStop = true;
            this.triangleButton.Text = "Triangle";
            this.triangleButton.UseVisualStyleBackColor = true;
            // 
            // circleButton
            // 
            this.circleButton.AutoSize = true;
            this.circleButton.Location = new System.Drawing.Point(6, 42);
            this.circleButton.Name = "circleButton";
            this.circleButton.Size = new System.Drawing.Size(51, 17);
            this.circleButton.TabIndex = 1;
            this.circleButton.TabStop = true;
            this.circleButton.Text = "Circle";
            this.circleButton.UseVisualStyleBackColor = true;
            // 
            // squareButton
            // 
            this.squareButton.AutoSize = true;
            this.squareButton.Location = new System.Drawing.Point(6, 19);
            this.squareButton.Name = "squareButton";
            this.squareButton.Size = new System.Drawing.Size(59, 17);
            this.squareButton.TabIndex = 0;
            this.squareButton.TabStop = true;
            this.squareButton.Text = "Square";
            this.squareButton.UseVisualStyleBackColor = true;
            // 
            // optionsBox
            // 
            this.optionsBox.Controls.Add(this.gravityCheckBox);
            this.optionsBox.Controls.Add(this.snapCheckBox);
            this.optionsBox.Controls.Add(this.outlineCheckBox);
            this.optionsBox.Location = new System.Drawing.Point(12, 183);
            this.optionsBox.Name = "optionsBox";
            this.optionsBox.Size = new System.Drawing.Size(98, 189);
            this.optionsBox.TabIndex = 2;
            this.optionsBox.TabStop = false;
            this.optionsBox.Text = "Options";
            // 
            // outlineCheckBox
            // 
            this.outlineCheckBox.AutoSize = true;
            this.outlineCheckBox.Location = new System.Drawing.Point(6, 19);
            this.outlineCheckBox.Name = "outlineCheckBox";
            this.outlineCheckBox.Size = new System.Drawing.Size(59, 17);
            this.outlineCheckBox.TabIndex = 0;
            this.outlineCheckBox.Text = "Outline";
            this.outlineCheckBox.UseVisualStyleBackColor = true;
            // 
            // snapCheckBox
            // 
            this.snapCheckBox.AutoSize = true;
            this.snapCheckBox.Location = new System.Drawing.Point(6, 42);
            this.snapCheckBox.Name = "snapCheckBox";
            this.snapCheckBox.Size = new System.Drawing.Size(85, 17);
            this.snapCheckBox.TabIndex = 1;
            this.snapCheckBox.Text = "Snap to Grid";
            this.snapCheckBox.UseVisualStyleBackColor = true;
            // 
            // gravityCheckBox
            // 
            this.gravityCheckBox.AutoSize = true;
            this.gravityCheckBox.Location = new System.Drawing.Point(6, 65);
            this.gravityCheckBox.Name = "gravityCheckBox";
            this.gravityCheckBox.Size = new System.Drawing.Size(95, 17);
            this.gravityCheckBox.TabIndex = 2;
            this.gravityCheckBox.Text = "Enable Gravity";
            this.gravityCheckBox.UseVisualStyleBackColor = true;
            // 
            // ShapeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 411);
            this.Controls.Add(this.optionsBox);
            this.Controls.Add(this.buttonGroupBox);
            this.Controls.Add(this.shapePanel);
            this.DoubleBuffered = true;
            this.Name = "ShapeForm";
            this.Text = "Shapes";
            this.buttonGroupBox.ResumeLayout(false);
            this.buttonGroupBox.PerformLayout();
            this.optionsBox.ResumeLayout(false);
            this.optionsBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel shapePanel;
        private System.Windows.Forms.GroupBox buttonGroupBox;
        private System.Windows.Forms.RadioButton squareButton;
        private System.Windows.Forms.RadioButton circleButton;
        private System.Windows.Forms.RadioButton triangleButton;
        private System.Windows.Forms.GroupBox optionsBox;
        private System.Windows.Forms.CheckBox outlineCheckBox;
        private System.Windows.Forms.CheckBox snapCheckBox;
        private System.Windows.Forms.CheckBox gravityCheckBox;
    }
}

