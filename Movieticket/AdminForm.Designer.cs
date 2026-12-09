namespace KinoTasalbar
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lst = new System.Windows.Forms.ListBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblGenre = new System.Windows.Forms.Label();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.lblMin = new System.Windows.Forms.Label();
            this.numMin = new System.Windows.Forms.NumericUpDown();
            this.lblAge = new System.Windows.Forms.Label();
            this.cboAge = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.pic = new System.Windows.Forms.PictureBox();
            this.btnPick = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // lst
            this.lst.Location = new System.Drawing.Point(12, 12);
            this.lst.Name = "lst";
            this.lst.Size = new System.Drawing.Size(210, 416);
            this.lst.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lst.FormattingEnabled = true;
            this.lst.SelectedIndexChanged += new System.EventHandler(this.lst_SelectedIndexChanged);
            // lblTitle
            this.lblTitle.Location = new System.Drawing.Point(250, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(40, 15);
            this.lblTitle.Text = "Нэр";
            this.lblTitle.AutoSize = true;
            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(250, 34);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(250, 23);
            // lblGenre
            this.lblGenre.Location = new System.Drawing.Point(250, 68);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(40, 15);
            this.lblGenre.Text = "Жанр";
            this.lblGenre.AutoSize = true;
            // txtGenre
            this.txtGenre.Location = new System.Drawing.Point(250, 88);
            this.txtGenre.Name = "txtGenre";
            this.txtGenre.Size = new System.Drawing.Size(250, 23);
            // lblMin
            this.lblMin.Location = new System.Drawing.Point(250, 122);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(100, 15);
            this.lblMin.Text = "Хугацаа (мин)";
            this.lblMin.AutoSize = true;
            // numMin
            this.numMin.Location = new System.Drawing.Point(250, 142);
            this.numMin.Name = "numMin";
            this.numMin.Size = new System.Drawing.Size(120, 23);
            this.numMin.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numMin.Maximum = new decimal(new int[] {400, 0, 0, 0});
            this.numMin.Value = new decimal(new int[] {100, 0, 0, 0});
            // lblAge
            this.lblAge.Location = new System.Drawing.Point(380, 122);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(30, 15);
            this.lblAge.Text = "Нас";
            this.lblAge.AutoSize = true;
            // cboAge
            this.cboAge.Location = new System.Drawing.Point(380, 142);
            this.cboAge.Name = "cboAge";
            this.cboAge.Size = new System.Drawing.Size(120, 23);
            this.cboAge.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAge.FormattingEnabled = true;
            this.cboAge.Items.AddRange(new object[] {"0+", "6+", "12+", "16+", "18+"});
            // lblPrice
            this.lblPrice.Location = new System.Drawing.Point(250, 176);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 15);
            this.lblPrice.Text = "Үндсэн үнэ (₮)";
            this.lblPrice.AutoSize = true;
            // numPrice
            this.numPrice.Location = new System.Drawing.Point(250, 196);
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(250, 23);
            this.numPrice.Increment = new decimal(new int[] {500, 0, 0, 0});
            this.numPrice.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numPrice.Minimum = new decimal(new int[] {1000, 0, 0, 0});
            this.numPrice.Value = new decimal(new int[] {12000, 0, 0, 0});
            // pic
            this.pic.Location = new System.Drawing.Point(520, 34);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(160, 240);
            this.pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic.TabStop = false;
            // btnPick
            this.btnPick.Location = new System.Drawing.Point(520, 282);
            this.btnPick.Name = "btnPick";
            this.btnPick.Size = new System.Drawing.Size(160, 30);
            this.btnPick.Text = "Постер сонгох...";
            this.btnPick.UseVisualStyleBackColor = true;
            this.btnPick.Click += new System.EventHandler(this.btnPick_Click);
            // btnNew
            this.btnNew.Location = new System.Drawing.Point(250, 300);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(120, 36);
            this.btnNew.Text = "Шинэ кино";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(380, 300);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 36);
            this.btnSave.Text = "Хадгалах";
            this.btnSave.BackColor = System.Drawing.Color.Gold;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(250, 344);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 36);
            this.btnDelete.Text = "Устгах";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // btnClose
            this.btnClose.Location = new System.Drawing.Point(380, 344);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 36);
            this.btnClose.Text = "Хаах";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.UseVisualStyleBackColor = true;
            this.Controls.Add(this.lst);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblGenre);
            this.Controls.Add(this.txtGenre);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.numMin);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.cboAge);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.pic);
            this.Controls.Add(this.btnPick);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            // AdminForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 440);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Админ — киноны удирдлага";
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox lst;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.NumericUpDown numMin;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.ComboBox cboAge;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Button btnPick;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
    }
}
