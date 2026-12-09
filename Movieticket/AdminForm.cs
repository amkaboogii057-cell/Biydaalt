using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KinoTasalbar
{
    // Админ: кино нэмэх, засах, устгах, постер сонгох (дизайн нь AdminForm.Designer.cs дотор)
    public partial class AdminForm : Form
    {
        private const string Password = "admin123";

        private Movie cur;
        private string pendingPoster;
        private bool loading;

        private static int Clamp(int v, int lo, int hi) { return Math.Max(lo, Math.Min(hi, v)); }

        // Нууц үг шалгах жижиг цонх
        public static bool Login()
        {
            using (var f = new Form
            {
                Text = "Админ нэвтрэх",
                ClientSize = new Size(300, 115),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                var l = new Label { Text = "Нууц үг", Left = 12, Top = 12, AutoSize = true };
                var tb = new TextBox { Left = 12, Top = 36, Width = 276, UseSystemPasswordChar = true };
                var ok = new Button { Text = "Нэвтрэх", Left = 213, Top = 74, Width = 75, DialogResult = DialogResult.OK };
                f.Controls.AddRange(new Control[] { l, tb, ok });
                f.AcceptButton = ok;
                if (f.ShowDialog() != DialogResult.OK) return false;
                if (tb.Text == Password) return true;
            }
            MessageBox.Show("Нууц үг буруу байна.", "Алдаа");
            return false;
        }

        public AdminForm()
        {
            InitializeComponent();
            RefreshList(null);
        }

        private void lst_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;
            cur = lst.SelectedItem as Movie;
            Fill();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            loading = true;
            lst.SelectedIndex = -1;
            loading = false;
            cur = null;
            Fill();
            txtTitle.Focus();
        }

        private void RefreshList(Movie select)
        {
            loading = true;
            lst.DataSource = null;
            lst.DataSource = DataStore.Movies.ToList();
            lst.DisplayMember = "Title";
            lst.SelectedItem = select;
            if (select == null && lst.Items.Count > 0) lst.SelectedIndex = 0;
            loading = false;
            cur = lst.SelectedItem as Movie;
            Fill();
        }

        private void Fill()
        {
            txtTitle.Text = cur != null ? cur.Title : "";
            txtGenre.Text = cur != null ? cur.Genre : "";
            numMin.Value = Clamp(cur != null ? cur.Minutes : 100, 1, 400);
            numPrice.Value = Clamp(cur != null ? cur.Price : 12000, 1000, 100000);
            cboAge.Text = cur != null ? cur.Age : "12+";
            pendingPoster = null;
            ShowPoster();
        }

        private void ShowPoster()
        {
            var old = pic.Image;
            if (pendingPoster != null)
            {
                try
                {
                    using (var fs = new FileStream(pendingPoster, FileMode.Open, FileAccess.Read))
                    using (var im = Image.FromStream(fs))
                        pic.Image = new Bitmap(im, 320, 480);
                }
                catch { pic.Image = null; }
            }
            else
            {
                var m = cur ?? new Movie { Id = 0, Title = "Шинэ кино" };
                pic.Image = PosterHelper.Get(m, 320, 480);
            }
            if (old != null) old.Dispose();
        }

        private void btnPick_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Title = "Постер сонгох", Filter = "Зураг (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                pendingPoster = dlg.FileName;
            }
            ShowPoster();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Киноны нэрээ оруулна уу.", "Анхааруулга");
                return;
            }
            var m = cur;
            if (m == null)
            {
                m = new Movie { Id = DataStore.Movies.Count == 0 ? 1 : DataStore.Movies.Max(x => x.Id) + 1 };
                DataStore.Movies.Add(m);
            }
            m.Title = txtTitle.Text.Trim();
            m.Genre = txtGenre.Text.Trim();
            m.Minutes = (int)numMin.Value;
            m.Age = cboAge.Text;
            m.Price = (int)numPrice.Value;

            if (pendingPoster != null)
            {
                string name = "movie" + m.Id + Path.GetExtension(pendingPoster).ToLower();
                File.Copy(pendingPoster, Path.Combine(DataStore.PosterDir, name), true);
                m.PosterFile = name;
            }
            DataStore.SaveMovies();
            RefreshList(m);
            MessageBox.Show("Хадгалагдлаа.", "Админ");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cur == null) { MessageBox.Show("Устгах киногоо сонгоно уу.", "Анхааруулга"); return; }
            bool hasActive = DataStore.Bookings.Any(b => b.MovieId == cur.Id && !b.Cancelled && b.ShowStart > DateTime.Now);
            if (hasActive)
            {
                MessageBox.Show("Энэ кинонд идэвхтэй захиалга байгаа тул устгах боломжгүй.", "Анхааруулга");
                return;
            }
            if (MessageBox.Show("\"" + cur.Title + "\" киног устгах уу?", "Баталгаажуулах",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            DataStore.Movies.Remove(cur);
            DataStore.SaveMovies();
            RefreshList(null);
        }
    }
}
