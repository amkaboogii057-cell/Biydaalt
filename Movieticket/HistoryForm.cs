using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KinoTasalbar
{
    // Захиалгын түүх харах, хайх, цуцлах (дизайн нь HistoryForm.Designer.cs дотор)
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            Reload();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Reload();
        }

        private void Reload()
        {
            dgv.Rows.Clear();
            string q = txtSearch.Text.Trim().ToLower();
            var list = DataStore.Bookings
                .Where(b => q == "" || b.Name.ToLower().Contains(q) || b.Phone.Contains(q) || b.Code.ToLower().Contains(q))
                .OrderByDescending(b => b.CreatedAt).ToList();

            foreach (var b in list)
            {
                int i = dgv.Rows.Add(b.Code, b.MovieTitle, b.Date.ToString("yyyy-MM-dd"), b.Time, b.Hall,
                    string.Join(", ", b.Seats), b.Name, b.Phone, b.Total.ToString("N0") + "₮",
                    b.Cancelled ? "Цуцлагдсан" : "Идэвхтэй");
                dgv.Rows[i].Tag = b;
                if (b.Cancelled) dgv.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
            }
            int active = list.Count(b => !b.Cancelled);
            lblInfo.Text = "Нийт " + list.Count + " захиалга · Идэвхтэй " + active + " · Цуцлагдсан " + (list.Count - active);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Booking b = dgv.CurrentRow == null ? null : dgv.CurrentRow.Tag as Booking;
            if (b == null)
            {
                MessageBox.Show("Цуцлах захиалгаа жагсаалтаас сонгоно уу.", "Анхааруулга");
                return;
            }
            if (b.Cancelled)
            {
                MessageBox.Show("Энэ захиалга аль хэдийн цуцлагдсан байна.", "Анхааруулга");
                return;
            }
            if (b.ShowStart <= DateTime.Now)
            {
                MessageBox.Show("Үзвэр эхэлсэн тул цуцлах боломжгүй.", "Анхааруулга");
                return;
            }
            var ok = MessageBox.Show(
                b.Code + " (" + b.MovieTitle + ", " + b.Date.ToString("yyyy-MM-dd") + " " + b.Time + ", " +
                string.Join(", ", b.Seats) + ") захиалгыг цуцлах уу?",
                "Баталгаажуулах", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            b.Cancelled = true;
            DataStore.SaveBookings();
            Reload();
        }
    }
}
