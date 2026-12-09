using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KinoTasalbar
{
    public partial class Form1 : Form
    {
        private readonly string[] showtimes = { "11:00", "13:30", "16:00", "18:30", "21:00" };
        private readonly string[] halls = { "Танхим 1", "Танхим 2", "VIP танхим" };
        private readonly string[] rows = { "A", "B", "C", "D", "E", "F", "G", "H" };
        private const int Cols = 10;
        private readonly string[] vipRows = { "G", "H" };
        private const int VipExtra = 5000;
        private readonly TicketType[] types =
        {
            new TicketType { Name = "Том хүн", Rate = 1.0 },
            new TicketType { Name = "Оюутан",  Rate = 0.7 },
            new TicketType { Name = "Хүүхэд",  Rate = 0.5 }
        };

        private readonly Dictionary<string, TicketType> selected = new();
        private readonly Dictionary<string, Label> priceLabels = new();

        private Movie CurMovie => lstMovies.SelectedItem as Movie;
        private string CurTime => lstTimes.SelectedItem?.ToString()?.Substring(0, 5);
        private string CurHall => halls[(CurMovie.Id + lstTimes.SelectedIndex) % halls.Length];
        private DateTime SelDate => DateTime.Today.AddDays(Math.Max(0, cboDay.SelectedIndex));
        private bool IsPast(string time) => SelDate.Date + TimeSpan.Parse(time) <= DateTime.Now;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                var d = DateTime.Today.AddDays(i);
                string name = i == 0 ? "Өнөөдөр " : i == 1 ? "Маргааш " : "";
                cboDay.Items.Add(name + d.ToString("yyyy-MM-dd"));
            }
            cboDay.SelectedIndex = 0;
            ReloadMovies();
        }

        
        private void ReloadMovies()
        {
            lstMovies.DataSource = null;
            lstMovies.DataSource = DataStore.Movies.ToList();
            lstMovies.DisplayMember = "Title";
            if (lstMovies.Items.Count > 0) lstMovies.SelectedIndex = 0;
            else { picPoster.Image = null; lblMovieInfo.Text = ""; FillTimes(); }
        }

        private void lstMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CurMovie == null) return;
            var old = picPoster.Image;
            picPoster.Image = PosterHelper.Get(CurMovie, 168, 252);
            old?.Dispose();
            lblMovieInfo.Text = $"{CurMovie.Genre}\n{CurMovie.Minutes} мин · {CurMovie.Age}\n{CurMovie.Price:N0}₮-аас";
            FillTimes();
        }

        
        private void cboDay_SelectedIndexChanged(object sender, EventArgs e) => FillTimes();

        private void FillTimes()
        {
            lstTimes.Items.Clear();
            selected.Clear();
            pnlSeats.Controls.Clear();
            if (CurMovie != null && cboDay.SelectedIndex >= 0)
            {
                for (int i = 0; i < showtimes.Length; i++)
                {
                    int left = rows.Length * Cols - DataStore.TakenSeats(CurMovie.Id, SelDate, showtimes[i]).Count;
                    string hall = halls[(CurMovie.Id + i) % halls.Length];
                    string tail = IsPast(showtimes[i]) ? "— өнгөрсөн" : $"({left} сул)";
                    lstTimes.Items.Add($"{showtimes[i]}   {hall}   {tail}");
                }
            }
            RefreshTickets();
            lblSeatInfo.Text = "Үзвэрийн цагаа сонгоно уу";
        }

        private void lstTimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTimes.SelectedIndex < 0) return;
            if (lstTimes.SelectedItem.ToString().Contains("өнгөрсөн"))
            {
                MessageBox.Show("Энэ үзвэр эхэлсэн байна. Өөр цаг сонгоно уу.", "Анхааруулга");
                lstTimes.SelectedIndex = -1;
                return;
            }
            selected.Clear();
            BuildSeats();
            RefreshTickets();
        }

        
        private void BuildSeats()
        {
            lblSeatInfo.Text = $"{CurMovie.Title} · {cboDay.Text} {CurTime} · {CurHall}";
            pnlSeats.Controls.Clear();
            var taken = DataStore.TakenSeats(CurMovie.Id, SelDate, CurTime);

            for (int r = 0; r < rows.Length; r++)
            {
                pnlSeats.Controls.Add(new Label { Text = rows[r], Left = 0, Top = r * 46 + 8, Width = 22, AutoSize = false });
                for (int c = 0; c < Cols; c++)
                {
                    string id = rows[r] + (c + 1);
                    var b = new Button
                    {
                        Text = (c + 1).ToString(),
                        Tag = id,
                        Width = 48,
                        Height = 40,
                        Left = 26 + c * 54,
                        Top = r * 46,
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.White
                    };
                    b.FlatAppearance.BorderSize = 0;
                    if (taken.Contains(id)) { b.BackColor = Color.DimGray; b.Enabled = false; }
                    else b.BackColor = SeatColor(id);
                    b.Click += Seat_Click;
                    pnlSeats.Controls.Add(b);
                }
            }
        }

        private Color SeatColor(string id) =>
            vipRows.Contains(id.Substring(0, 1)) ? Color.MediumPurple : Color.SteelBlue;

        private void Seat_Click(object sender, EventArgs e)
        {
            var b = (Button)sender;
            string id = (string)b.Tag;
            if (selected.ContainsKey(id))
            {
                selected.Remove(id);
                b.BackColor = SeatColor(id);
                b.ForeColor = Color.White;
            }
            else
            {
                if (selected.Count >= 6)
                {
                    MessageBox.Show("Нэг удаад хамгийн ихдээ 6 суудал сонгоно.", "Анхааруулга");
                    return;
                }
                selected[id] = types[0];
                b.BackColor = Color.Gold;
                b.ForeColor = Color.Black;
            }
            RefreshTickets();
        }

        
        private int SeatPrice(string id)
        {
            int baseP = CurMovie.Price + (Array.IndexOf(showtimes, CurTime) >= 3 ? 2000 : 0); // орой +2000
            int vip = vipRows.Contains(id.Substring(0, 1)) ? VipExtra : 0;
            double p = baseP * selected[id].Rate + vip;
            return (int)(Math.Round(p / 100.0, MidpointRounding.AwayFromZero) * 100);
        }

        private void RefreshTickets()
        {
            flpTickets.Controls.Clear();
            priceLabels.Clear();
            foreach (var id in selected.Keys.OrderBy(s => s))
            {
                var row = new Panel { Width = 215, Height = 58 };
                var seatLbl = new Label { Text = "Суудал " + id, Left = 0, Top = 2, Width = 100 };
                var priceLbl = new Label
                {
                    Text = SeatPrice(id).ToString("N0") + "₮",
                    Left = 105, Top = 2, Width = 105,
                    TextAlign = ContentAlignment.TopRight,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                var cbo = new ComboBox { Left = 0, Top = 26, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
                cbo.Items.AddRange(types);
                cbo.SelectedItem = selected[id];
                string seatId = id;
                cbo.SelectedIndexChanged += (s, ev) =>
                {
                    selected[seatId] = (TicketType)cbo.SelectedItem;
                    priceLabels[seatId].Text = SeatPrice(seatId).ToString("N0") + "₮";
                    UpdateTotal();
                };
                priceLabels[id] = priceLbl;
                row.Controls.AddRange(new Control[] { seatLbl, priceLbl, cbo });
                flpTickets.Controls.Add(row);
            }
            UpdateTotal();
        }

        private int Total() => selected.Keys.Sum(SeatPrice);

        private void UpdateTotal() => lblTotal.Text = "Нийт: " + (selected.Count == 0 ? 0 : Total()).ToString("N0") + "₮";

        
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (lstTimes.SelectedIndex < 0 || selected.Count == 0)
            {
                MessageBox.Show("Эхлээд кино, цаг, суудлаа сонгоно уу.", "Анхааруулга");
                return;
            }
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Нэрээ оруулна уу.", "Анхааруулга");
                txtName.Focus();
                return;
            }
            if (txtPhone.Text.Length != 8 || !txtPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Утасны дугаар 8 оронтой тоо байх ёстой.", "Анхааруулга");
                txtPhone.Focus();
                return;
            }

            var booking = new Booking
            {
                Code = "KT-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper(),
                MovieId = CurMovie.Id,
                MovieTitle = CurMovie.Title,
                Date = SelDate,
                Time = CurTime,
                Hall = CurHall,
                Seats = selected.Keys.OrderBy(s => s).ToList(),
                Name = txtName.Text.Trim(),
                Phone = txtPhone.Text,
                Total = Total(),
                CreatedAt = DateTime.Now
            };
            DataStore.Bookings.Add(booking);
            DataStore.SaveBookings();

            MessageBox.Show(
                $"Кино: {booking.MovieTitle}\nӨдөр: {booking.Date:yyyy-MM-dd}  {booking.Time}\nТанхим: {booking.Hall}\n" +
                $"Суудал: {string.Join(", ", booking.Seats)}\nЗахиалагч: {booking.Name} ({booking.Phone})\n" +
                $"Төлөх дүн: {booking.Total:N0}₮\n\nКод: {booking.Code}",
                "Захиалга амжилттай", MessageBoxButtons.OK, MessageBoxIcon.Information);

            int keepTime = lstTimes.SelectedIndex;
            txtName.Clear();
            txtPhone.Clear();
            FillTimes();                 
            lstTimes.SelectedIndex = keepTime;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            int keepTime = lstTimes.SelectedIndex;
            txtName.Clear();
            txtPhone.Clear();
            selected.Clear();
            if (keepTime >= 0) BuildSeats();
            RefreshTickets();
        }

        
        private void btnHistory_Click(object sender, EventArgs e)
        {
            using var f = new HistoryForm();
            f.ShowDialog(this);
            FillTimes();   
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (!AdminForm.Login()) return;
            using var f = new AdminForm();
            f.ShowDialog(this);
            ReloadMovies();
        }
    }
}
