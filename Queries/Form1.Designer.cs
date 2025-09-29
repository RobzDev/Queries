namespace Queries
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbViewOption = new ComboBox();
            dtgvViews = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dtgvViews).BeginInit();
            SuspendLayout();
            // 
            // cbViewOption
            // 
            cbViewOption.FormattingEnabled = true;
            cbViewOption.Location = new Point(188, 52);
            cbViewOption.Name = "cbViewOption";
            cbViewOption.Size = new Size(225, 23);
            cbViewOption.TabIndex = 0;
            cbViewOption.SelectedIndexChanged += cbViewOption_SelectedIndexChanged;
            // 
            // dtgvViews
            // 
            dtgvViews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvViews.Location = new Point(112, 106);
            dtgvViews.Name = "dtgvViews";
            dtgvViews.ReadOnly = true;
            dtgvViews.Size = new Size(418, 294);
            dtgvViews.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 446);
            Controls.Add(dtgvViews);
            Controls.Add(cbViewOption);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dtgvViews).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cbViewOption;
        private DataGridView dtgvViews;
    }
}
