using System;

using System.Collections.Generic;

using System.Linq;

using System.Drawing;

using System.Windows.Forms;
namespace KinoTasalbar
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpMovies = new GroupBox();
            lstMovies = new ListBox();
            picPoster = new PictureBox();
            lblMovieInfo = new Label();
            grpTime = new GroupBox();
            cboDay = new ComboBox();
            lstTimes = new ListBox();
            btnHistory = new Button();
            btnAdmin = new Button();
            grpSeats = new GroupBox();
            lblSeatInfo = new Label();
            lblScreen = new Label();
            pnlSeats = new Panel();
            lblFree = new Label();
            lblVip = new Label();
            lblSel = new Label();
            lblTaken = new Label();
            grpPrice = new GroupBox();
            flpTickets = new FlowLayoutPanel();
            lblTotal = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            btnPay = new Button();
            btnReset = new Button();

            SuspendLayout();

            
            grpMovies.Text = "1. Киноны жагсаалт";
            grpMovies.SetBounds(12, 12, 300, 220);
            grpMovies.Controls.AddRange(new Control[] { lstMovies, picPoster, lblMovieInfo });
            lstMovies.SetBounds(10, 24, 190, 186);
            lstMovies.Font = new Font("Segoe UI", 10F);
            lstMovies.SelectedIndexChanged += lstMovies_SelectedIndexChanged;
            picPoster.SetBounds(206, 24, 84, 126);
            picPoster.SizeMode = PictureBoxSizeMode.StretchImage;
            picPoster.BorderStyle = BorderStyle.FixedSingle;
            lblMovieInfo.SetBounds(206, 154, 90, 62);
            lblMovieInfo.Font = new Font("Segoe UI", 8F);

            // grpTime
            grpTime.Text = "2. Үзвэрийн цаг";
            grpTime.SetBounds(12, 240, 300, 400);
            grpTime.Controls.AddRange(new Control[] { cboDay, lstTimes, btnHistory, btnAdmin });
            cboDay.SetBounds(10, 28, 280, 28);
            cboDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDay.Font = new Font("Segoe UI", 10F);
            cboDay.SelectedIndexChanged += cboDay_SelectedIndexChanged;
            lstTimes.SetBounds(10, 66, 280, 250);
            lstTimes.Font = new Font("Segoe UI", 11F);
            lstTimes.ItemHeight = 28;
            lstTimes.SelectedIndexChanged += lstTimes_SelectedIndexChanged;
            btnHistory.SetBounds(10, 326, 280, 32);
            btnHistory.Text = "Захиалгын түүх / цуцлах";
            btnHistory.Click += btnHistory_Click;
            btnAdmin.SetBounds(10, 362, 280, 32);
            btnAdmin.Text = "Админ (кино нэмэх / засах)";
            btnAdmin.Click += btnAdmin_Click;

            
            grpSeats.Text = "3. Суудал сонгох";
            grpSeats.SetBounds(320, 12, 600, 628);
            grpSeats.Controls.AddRange(new Control[] { lblSeatInfo, lblScreen, pnlSeats, lblFree, lblVip, lblSel, lblTaken });
            lblSeatInfo.SetBounds(12, 26, 576, 24);
            lblSeatInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeatInfo.Text = "Кино болон цагаа сонгоно уу";
            lblScreen.SetBounds(90, 60, 420, 24);
            lblScreen.Text = "ДЭЛГЭЦ";
            lblScreen.TextAlign = ContentAlignment.MiddleCenter;
            lblScreen.BackColor = Color.Gold;
            pnlSeats.SetBounds(12, 100, 576, 380);

            SetLegend(lblFree, "Сул", Color.SteelBlue, 12);
            SetLegend(lblVip, "VIP +5,000₮", Color.MediumPurple, 150);
            SetLegend(lblSel, "Сонгосон", Color.Gold, 300);
            SetLegend(lblTaken, "Захиалсан", Color.DimGray, 440);

            
            grpPrice.Text = "4. Тасалбарын үнэ";
            grpPrice.SetBounds(928, 12, 260, 628);
            grpPrice.Controls.AddRange(new Control[] { flpTickets, lblTotal, lblName, txtName, lblPhone, txtPhone, btnPay, btnReset });
            flpTickets.SetBounds(10, 24, 240, 330);
            flpTickets.FlowDirection = FlowDirection.TopDown;
            flpTickets.WrapContents = false;
            flpTickets.AutoScroll = true;
            lblTotal.SetBounds(10, 364, 240, 36);
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.Text = "Нийт: 0₮";
            lblName.SetBounds(10, 410, 240, 20);
            lblName.Text = "Нэр";
            txtName.SetBounds(10, 432, 240, 27);
            lblPhone.SetBounds(10, 468, 240, 20);
            lblPhone.Text = "Утас (8 оронтой)";
            txtPhone.SetBounds(10, 490, 240, 27);
            txtPhone.MaxLength = 8;
            btnPay.SetBounds(10, 530, 240, 40);
            btnPay.Text = "Захиалга баталгаажуулах";
            btnPay.BackColor = Color.Gold;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Click += btnPay_Click;
            btnReset.SetBounds(10, 578, 240, 34);
            btnReset.Text = "Цэвэрлэх";
            btnReset.Click += btnReset_Click;

            
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 652);
            Controls.AddRange(new Control[] { grpMovies, grpTime, grpSeats, grpPrice });
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Кино тасалбар захиалга";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        private static void SetLegend(Label l, string text, Color c, int x)
        {
            l.SetBounds(x, 490, 120, 24);
            l.Text = text;
            l.BackColor = c;
            l.ForeColor = Color.White;
            l.TextAlign = ContentAlignment.MiddleCenter;
        }

        private GroupBox grpMovies, grpTime, grpSeats, grpPrice;
        private ListBox lstMovies, lstTimes;
        private ComboBox cboDay;
        private PictureBox picPoster;
        private Label lblMovieInfo, lblSeatInfo, lblScreen, lblFree, lblVip, lblSel, lblTaken, lblTotal, lblName, lblPhone;
        private Panel pnlSeats;
        private FlowLayoutPanel flpTickets;
        private TextBox txtName, txtPhone;
        private Button btnPay, btnReset, btnHistory, btnAdmin;
    }
}
