namespace MetaTaxAssign
{
    partial class AlignmentQuality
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlignmentQuality));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboReadLength = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cboAlignmentlength = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboAlignmentPercentIdentity = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.txtCutoff = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.txtCutoff);
            this.groupBox1.Controls.Add(this.btnFilter);
            this.groupBox1.Controls.Add(this.cboAlignmentPercentIdentity);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboAlignmentlength);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cboReadLength);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(548, 397);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Data selection";
            // 
            // cboReadLength
            // 
            this.cboReadLength.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReadLength.FormattingEnabled = true;
            this.cboReadLength.Location = new System.Drawing.Point(386, 35);
            this.cboReadLength.Name = "cboReadLength";
            this.cboReadLength.Size = new System.Drawing.Size(156, 21);
            this.cboReadLength.TabIndex = 4;
            this.cboReadLength.SelectedIndexChanged += new System.EventHandler(this.cboReadLength_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 38);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(148, 13);
            this.label12.TabIndex = 3;
            this.label12.Text = "Select the read length column";
            // 
            // cboAlignmentlength
            // 
            this.cboAlignmentlength.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlignmentlength.FormattingEnabled = true;
            this.cboAlignmentlength.Location = new System.Drawing.Point(386, 62);
            this.cboAlignmentlength.Name = "cboAlignmentlength";
            this.cboAlignmentlength.Size = new System.Drawing.Size(156, 21);
            this.cboAlignmentlength.TabIndex = 6;
            this.cboAlignmentlength.SelectedIndexChanged += new System.EventHandler(this.cboAlignmentlength_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Select the alignment length column";
            // 
            // cboAlignmentPercentIdentity
            // 
            this.cboAlignmentPercentIdentity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlignmentPercentIdentity.FormattingEnabled = true;
            this.cboAlignmentPercentIdentity.Location = new System.Drawing.Point(386, 89);
            this.cboAlignmentPercentIdentity.Name = "cboAlignmentPercentIdentity";
            this.cboAlignmentPercentIdentity.Size = new System.Drawing.Size(156, 21);
            this.cboAlignmentPercentIdentity.TabIndex = 8;
            this.cboAlignmentPercentIdentity.SelectedIndexChanged += new System.EventHandler(this.cboAlignmentPercentIdentity_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(215, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Select the alignment percent identity column";
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(467, 142);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(75, 23);
            this.btnFilter.TabIndex = 9;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // txtCutoff
            // 
            this.txtCutoff.Location = new System.Drawing.Point(386, 116);
            this.txtCutoff.Name = "txtCutoff";
            this.txtCutoff.Size = new System.Drawing.Size(156, 20);
            this.txtCutoff.TabIndex = 10;
            this.txtCutoff.TextChanged += new System.EventHandler(this.txtCutoff_TextChanged);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(479, 415);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAccept
            // 
            this.btnAccept.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAccept.Enabled = false;
            this.btnAccept.Location = new System.Drawing.Point(398, 415);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(75, 23);
            this.btnAccept.TabIndex = 9;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = true;
            // 
            // AlignmentQuality
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(572, 450);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "AlignmentQuality";
            this.Text = "Alignment quality";
            this.Load += new System.EventHandler(this.AlignmentQuality_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboAlignmentPercentIdentity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboAlignmentlength;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboReadLength;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.TextBox txtCutoff;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAccept;
    }
}