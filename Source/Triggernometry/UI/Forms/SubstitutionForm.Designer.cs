namespace Triggernometry.UI.Forms
{
    partial class SubstitutionForm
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
            this.pnlButtonsSpacing = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.grpSubstitution = new System.Windows.Forms.GroupBox();
            this.tableSubstitution = new System.Windows.Forms.TableLayoutPanel();
            this.clbScope = new System.Windows.Forms.CheckedListBox();
            this.chkIsRegex = new System.Windows.Forms.CheckBox();
            this.lblScope = new System.Windows.Forms.Label();
            this.txtReplaceWith = new System.Windows.Forms.TextBox();
            this.lblReplaceWith = new System.Windows.Forms.Label();
            this.lblSearchFor = new System.Windows.Forms.Label();
            this.txtSearchFor = new System.Windows.Forms.TextBox();
            this.pnlButtons.SuspendLayout();
            this.grpSubstitution.SuspendLayout();
            this.tableSubstitution.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlButtonsSpacing
            // 
            this.pnlButtonsSpacing.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtonsSpacing.Location = new System.Drawing.Point(10, 206);
            this.pnlButtonsSpacing.Name = "pnlButtonsSpacing";
            this.pnlButtonsSpacing.Size = new System.Drawing.Size(564, 10);
            this.pnlButtonsSpacing.TabIndex = 21;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnOk);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(10, 216);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(564, 35);
            this.pnlButtons.TabIndex = 22;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCancel.Location = new System.Drawing.Point(414, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnOk.Enabled = false;
            this.btnOk.Location = new System.Drawing.Point(0, 0);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(150, 35);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // grpSubstitution
            // 
            this.grpSubstitution.AutoSize = true;
            this.grpSubstitution.Controls.Add(this.tableSubstitution);
            this.grpSubstitution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSubstitution.Location = new System.Drawing.Point(10, 10);
            this.grpSubstitution.Name = "grpSubstitution";
            this.grpSubstitution.Padding = new System.Windows.Forms.Padding(10);
            this.grpSubstitution.Size = new System.Drawing.Size(564, 196);
            this.grpSubstitution.TabIndex = 23;
            this.grpSubstitution.TabStop = false;
            this.grpSubstitution.Text = " Substitution settings ";
            // 
            // tableSubstitution
            // 
            this.tableSubstitution.AutoSize = true;
            this.tableSubstitution.ColumnCount = 2;
            this.tableSubstitution.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableSubstitution.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSubstitution.Controls.Add(this.clbScope, 1, 2);
            this.tableSubstitution.Controls.Add(this.lblScope, 0, 2);
            this.tableSubstitution.Controls.Add(this.chkIsRegex, 1, 4);
            this.tableSubstitution.Controls.Add(this.txtReplaceWith, 1, 1);
            this.tableSubstitution.Controls.Add(this.lblReplaceWith, 0, 1);
            this.tableSubstitution.Controls.Add(this.lblSearchFor, 0, 0);
            this.tableSubstitution.Controls.Add(this.txtSearchFor, 1, 0);
            this.tableSubstitution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSubstitution.Location = new System.Drawing.Point(10, 23);
            this.tableSubstitution.Name = "tableSubstitution";
            this.tableSubstitution.RowCount = 5;
            this.tableSubstitution.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableSubstitution.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableSubstitution.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableSubstitution.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSubstitution.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableSubstitution.Size = new System.Drawing.Size(544, 163);
            this.tableSubstitution.TabIndex = 0;
            // 
            // clbScope
            // 
            this.clbScope.CheckOnClick = true;
            this.clbScope.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbScope.FormattingEnabled = true;
            this.clbScope.IntegralHeight = false;
            this.clbScope.Items.AddRange(new object[] {
            "Regular expression capture group results",
            "All numeric expressions",
            "All string expressions",
            "Text to speech messages"});
            this.clbScope.Location = new System.Drawing.Point(78, 55);
            this.clbScope.Name = "clbScope";
            this.tableSubstitution.SetRowSpan(this.clbScope, 2);
            this.clbScope.Size = new System.Drawing.Size(463, 105);
            this.clbScope.TabIndex = 5;
            // 
            // chkIsRegex
            // 
            this.chkIsRegex.AutoSize = true;
            this.chkIsRegex.Name = "chkIsRegex";
            this.chkIsRegex.TabIndex = 6;
            this.chkIsRegex.Text = "Search for is a regular expression";
            this.chkIsRegex.UseVisualStyleBackColor = true;
            // 
            // lblScope
            // 
            this.lblScope.AutoEllipsis = true;
            this.lblScope.AutoSize = true;
            this.lblScope.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblScope.Location = new System.Drawing.Point(3, 52);
            this.lblScope.Name = "lblScope";
            this.lblScope.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblScope.Size = new System.Drawing.Size(69, 17);
            this.lblScope.TabIndex = 4;
            this.lblScope.Text = "Scope";
            this.lblScope.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReplaceWith
            // 
            this.txtReplaceWith.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReplaceWith.Location = new System.Drawing.Point(78, 29);
            this.txtReplaceWith.Name = "txtReplaceWith";
            this.txtReplaceWith.Size = new System.Drawing.Size(463, 20);
            this.txtReplaceWith.TabIndex = 3;
            // 
            // lblReplaceWith
            // 
            this.lblReplaceWith.AutoEllipsis = true;
            this.lblReplaceWith.AutoSize = true;
            this.lblReplaceWith.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplaceWith.Location = new System.Drawing.Point(3, 26);
            this.lblReplaceWith.Name = "lblReplaceWith";
            this.lblReplaceWith.Size = new System.Drawing.Size(69, 26);
            this.lblReplaceWith.TabIndex = 2;
            this.lblReplaceWith.Text = "Replace with";
            this.lblReplaceWith.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSearchFor
            // 
            this.lblSearchFor.AutoEllipsis = true;
            this.lblSearchFor.AutoSize = true;
            this.lblSearchFor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearchFor.Location = new System.Drawing.Point(3, 0);
            this.lblSearchFor.Name = "lblSearchFor";
            this.lblSearchFor.Size = new System.Drawing.Size(69, 26);
            this.lblSearchFor.TabIndex = 0;
            this.lblSearchFor.Text = "Search for";
            this.lblSearchFor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearchFor
            // 
            this.txtSearchFor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearchFor.Location = new System.Drawing.Point(78, 3);
            this.txtSearchFor.Name = "txtSearchFor";
            this.txtSearchFor.Size = new System.Drawing.Size(463, 20);
            this.txtSearchFor.TabIndex = 1;
            this.txtSearchFor.TextChanged += new System.EventHandler(this.txtSearchFor_TextChanged);
            // 
            // SubstitutionForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(584, 261);
            this.Controls.Add(this.grpSubstitution);
            this.Controls.Add(this.pnlButtonsSpacing);
            this.Controls.Add(this.pnlButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MinimumSize = new System.Drawing.Size(600, 300);
            this.Name = "SubstitutionForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SubstitutionForm";
            this.pnlButtons.ResumeLayout(false);
            this.grpSubstitution.ResumeLayout(false);
            this.grpSubstitution.PerformLayout();
            this.tableSubstitution.ResumeLayout(false);
            this.tableSubstitution.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlButtonsSpacing;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.GroupBox grpSubstitution;
        private System.Windows.Forms.TableLayoutPanel tableSubstitution;
        private System.Windows.Forms.Label lblSearchFor;
        private System.Windows.Forms.TextBox txtSearchFor;
        private System.Windows.Forms.Label lblScope;
        private System.Windows.Forms.TextBox txtReplaceWith;
        private System.Windows.Forms.Label lblReplaceWith;
        private System.Windows.Forms.CheckedListBox clbScope;
        private System.Windows.Forms.CheckBox chkIsRegex;
    }
}