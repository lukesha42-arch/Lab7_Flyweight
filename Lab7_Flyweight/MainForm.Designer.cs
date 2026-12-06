namespace Lab7_Flyweight
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            this.pbField = new System.Windows.Forms.PictureBox();
            this.lblStats = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblN = new System.Windows.Forms.Label();
            this.nudN = new System.Windows.Forms.NumericUpDown();
            this.lblFill = new System.Windows.Forms.Label();
            this.nudFill = new System.Windows.Forms.NumericUpDown();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblPlace = new System.Windows.Forms.Label();
            this.cbKind = new System.Windows.Forms.ComboBox();
            this.lblRemove = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbField)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFill)).BeginInit();
            this.SuspendLayout();
            // 
            // pbField
            // 
            this.pbField.BackColor = System.Drawing.Color.White;
            this.pbField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbField.Name = "pbField";
            this.pbField.TabStop = false;
            this.pbField.Paint += new System.Windows.Forms.PaintEventHandler(this.pbField_Paint);
            this.pbField.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbField_MouseClick);
            this.pbField.Resize += new System.EventHandler(this.pbField_Resize);
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(900, 44);
            this.lblStats.Text = "";
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblN);
            this.panelTop.Controls.Add(this.nudN);
            this.panelTop.Controls.Add(this.lblFill);
            this.panelTop.Controls.Add(this.nudFill);
            this.panelTop.Controls.Add(this.btnGenerate);
            this.panelTop.Controls.Add(this.lblPlace);
            this.panelTop.Controls.Add(this.cbKind);
            this.panelTop.Controls.Add(this.lblRemove);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelTop.Size = new System.Drawing.Size(800, 40);
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblN.Name = "lblN";
            this.lblN.Text = "n =";
            // 
            // nudN
            // 
            this.nudN.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.nudN.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudN.Name = "nudN";
            this.nudN.Size = new System.Drawing.Size(60, 23);
            this.nudN.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblFill
            // 
            this.lblFill.AutoSize = true;
            this.lblFill.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblFill.Name = "lblFill";
            this.lblFill.Text = "Заповнення, %:";
            // 
            // nudFill
            // 
            this.nudFill.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudFill.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudFill.Name = "nudFill";
            this.nudFill.Size = new System.Drawing.Size(60, 23);
            this.nudFill.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // btnGenerate
            // 
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(130, 27);
            this.btnGenerate.Text = "Згенерувати поле";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblPlace
            // 
            this.lblPlace.AutoSize = true;
            this.lblPlace.Margin = new System.Windows.Forms.Padding(12, 8, 3, 3);
            this.lblPlace.Name = "lblPlace";
            this.lblPlace.Text = "ЛКМ — поставити:";
            // 
            // cbKind
            // 
            this.cbKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbKind.FormattingEnabled = true;
            this.cbKind.Name = "cbKind";
            this.cbKind.Size = new System.Drawing.Size(110, 23);
            // 
            // lblRemove
            // 
            this.lblRemove.AutoSize = true;
            this.lblRemove.Margin = new System.Windows.Forms.Padding(6, 8, 3, 3);
            this.lblRemove.Name = "lblRemove";
            this.lblRemove.Text = "ПКМ — прибрати";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 760);
            this.Controls.Add(this.pbField);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.panelTop);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лаб. 7 — Легковаговик: ігрове поле n×n з шариками 5 видів";
            ((System.ComponentModel.ISupportInitialize)(this.pbField)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFill)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pbField;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.FlowLayoutPanel panelTop;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.NumericUpDown nudN;
        private System.Windows.Forms.Label lblFill;
        private System.Windows.Forms.NumericUpDown nudFill;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblPlace;
        private System.Windows.Forms.ComboBox cbKind;
        private System.Windows.Forms.Label lblRemove;
    }
}
