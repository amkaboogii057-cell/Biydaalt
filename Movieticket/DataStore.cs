using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KinoTasalbar
{
    
    public static class DataStore
    {
        
        private const string Server = "localhost";
        private const string Port = "3306";
        private const string DbName = "kino_db";
        private const string User = "root";
        private const string Pass = "@mr$uLd0104";      
        

        private static string ServerConn
        {
            get { return "Server=" + Server + ";Port=" + Port + ";Uid=" + User + ";Pwd=" + Pass + ";CharSet=utf8mb4;"; }
        }
        private static string DbConn { get { return ServerConn + "Database=" + DbName + ";"; } }

        public static readonly string PosterDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "posters");

        public static List<Movie> Movies { get; private set; }
        public static List<Booking> Bookings { get; private set; }

        static DataStore()
        {
            Directory.CreateDirectory(PosterDir);
            Movies = new List<Movie>();
            Bookings = new List<Booking>();
            try
            {
                bool isNew = EnsureDatabase();
                if (isNew)
                {
                    Movies = Seed();
                    SaveMovies();
                }
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "MySQL сервертэй холбогдож чадсангүй.\n\n" +
                    "1) XAMPP дээр MySQL-ийг Start хийсэн эсэхийг шалгана уу.\n" +
                    "2) DataStore.cs дээрх User, Pass зөв эсэхийг шалгана уу.\n\n" +
                    "Алдаа: " + ex.Message,
                    "Өгөгдлийн сангийн алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        private static MySqlConnection Open()
        {
            var cn = new MySqlConnection(DbConn);
            cn.Open();
            return cn;
        }

        private static void Exec(MySqlConnection cn, string sql)
        {
            using (var cmd = new MySqlCommand(sql, cn))
                cmd.ExecuteNonQuery();
        }

        
        private static bool EnsureDatabase()
        {
            bool exists;
            using (var cn = new MySqlConnection(ServerConn))
            {
                cn.Open();
                Exec(cn, "CREATE DATABASE IF NOT EXISTS `" + DbName + "` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci");
                using (var cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @db AND LOWER(table_name) = 'movies'", cn))
                {
                    cmd.Parameters.AddWithValue("@db", DbName);
                    exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }

            using (var cn = Open())
            {
                Exec(cn, @"CREATE TABLE IF NOT EXISTS Movies (
                    Id          INT NOT NULL PRIMARY KEY,
                    Title       VARCHAR(150) NOT NULL,
                    Genre       VARCHAR(80),
                    Minutes     INT,
                    Age         VARCHAR(10),
                    Price       INT,
                    PosterFile  VARCHAR(100)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");

                Exec(cn, @"CREATE TABLE IF NOT EXISTS Bookings (
                    Code          VARCHAR(20) NOT NULL PRIMARY KEY,
                    MovieId       INT NOT NULL,
                    MovieTitle    VARCHAR(150),
                    ShowDate      DATE NOT NULL,
                    ShowTime      VARCHAR(5) NOT NULL,
                    Hall          VARCHAR(50),
                    CustomerName  VARCHAR(100),
                    Phone         VARCHAR(20),
                    Total         INT,
                    Cancelled     TINYINT(1) NOT NULL DEFAULT 0,
                    CreatedAt     DATETIME,
                    INDEX idx_show (MovieId, ShowDate, ShowTime)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");

                Exec(cn, @"CREATE TABLE IF NOT EXISTS BookingSeats (
                    BookingCode  VARCHAR(20) NOT NULL,
                    Seat         VARCHAR(5) NOT NULL,
                    PRIMARY KEY (BookingCode, Seat),
                    CONSTRAINT fk_seat_booking FOREIGN KEY (BookingCode) REFERENCES Bookings(Code) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");
            }
            return !exists;
        }

        private static List<Movie> Seed()
        {
            return new List<Movie>
            {
                new Movie { Id = 1, Title = "Сүүдэрт хот",  Genre = "Триллер",     Minutes = 118, Age = "16+", Price = 12000 },
                new Movie { Id = 2, Title = "Алтан говь",   Genre = "Адал явдал",  Minutes = 104, Age = "12+", Price = 14000 },
                new Movie { Id = 3, Title = "Од руу аялал", Genre = "Уран зөгнөл", Minutes = 132, Age = "6+",  Price = 16000 },
                new Movie { Id = 4, Title = "Хайрын зун",   Genre = "Романтик",    Minutes = 96,  Age = "12+", Price = 12000 }
            };
        }

        private static string Str(MySqlDataReader r, int i) { return r.IsDBNull(i) ? "" : Convert.ToString(r[i]); }
        private static int Int(MySqlDataReader r, int i) { return r.IsDBNull(i) ? 0 : Convert.ToInt32(r[i]); }
        private static DateTime Dt(MySqlDataReader r, int i) { return r.IsDBNull(i) ? DateTime.Now : Convert.ToDateTime(r[i]); }

        
        private static void LoadAll()
        {
            var movies = new List<Movie>();
            var bookings = new List<Booking>();
            var byCode = new Dictionary<string, Booking>();

            using (var cn = Open())
            {
                using (var cmd = new MySqlCommand("SELECT Id, Title, Genre, Minutes, Age, Price, PosterFile FROM Movies ORDER BY Id", cn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        movies.Add(new Movie
                        {
                            Id = Int(r, 0),
                            Title = Str(r, 1),
                            Genre = Str(r, 2),
                            Minutes = Int(r, 3),
                            Age = Str(r, 4),
                            Price = Int(r, 5),
                            PosterFile = Str(r, 6)
                        });

                using (var cmd = new MySqlCommand(
                    "SELECT Code, MovieId, MovieTitle, ShowDate, ShowTime, Hall, CustomerName, Phone, Total, Cancelled, CreatedAt FROM Bookings", cn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var b = new Booking
                        {
                            Code = Str(r, 0),
                            MovieId = Int(r, 1),
                            MovieTitle = Str(r, 2),
                            Date = Dt(r, 3).Date,
                            Time = Str(r, 4),
                            Hall = Str(r, 5),
                            Name = Str(r, 6),
                            Phone = Str(r, 7),
                            Total = Int(r, 8),
                            Cancelled = Int(r, 9) == 1,
                            CreatedAt = Dt(r, 10)
                        };
                        bookings.Add(b);
                        byCode[b.Code] = b;
                    }

                using (var cmd = new MySqlCommand("SELECT BookingCode, Seat FROM BookingSeats ORDER BY Seat", cn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        Booking b;
                        if (byCode.TryGetValue(Str(r, 0), out b)) b.Seats.Add(Str(r, 1));
                    }
            }
            Movies = movies;
            Bookings = bookings;
        }

        
        public static void SaveMovies()
        {
            using (var cn = Open())
            using (var tx = cn.BeginTransaction())
            {
                foreach (var m in Movies)
                {
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO Movies (Id, Title, Genre, Minutes, Age, Price, PosterFile) " +
                        "VALUES (@id, @t, @g, @m, @a, @p, @f) " +
                        "ON DUPLICATE KEY UPDATE Title = VALUES(Title), Genre = VALUES(Genre), Minutes = VALUES(Minutes), " +
                        "Age = VALUES(Age), Price = VALUES(Price), PosterFile = VALUES(PosterFile)", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", m.Id);
                        cmd.Parameters.AddWithValue("@t", m.Title);
                        cmd.Parameters.AddWithValue("@g", m.Genre);
                        cmd.Parameters.AddWithValue("@m", m.Minutes);
                        cmd.Parameters.AddWithValue("@a", m.Age);
                        cmd.Parameters.AddWithValue("@p", m.Price);
                        cmd.Parameters.AddWithValue("@f", m.PosterFile ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
                string ids = Movies.Count == 0 ? "-1" : string.Join(",", Movies.Select(x => x.Id));
                using (var cmd = new MySqlCommand("DELETE FROM Movies WHERE Id NOT IN (" + ids + ")", cn, tx))
                    cmd.ExecuteNonQuery();
                tx.Commit();
            }
        }

        
        public static void SaveBookings()
        {
            using (var cn = Open())
            using (var tx = cn.BeginTransaction())
            {
                foreach (var b in Bookings)
                {
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO Bookings (Code, MovieId, MovieTitle, ShowDate, ShowTime, Hall, CustomerName, Phone, Total, Cancelled, CreatedAt) " +
                        "VALUES (@c, @mid, @mt, @d, @t, @h, @n, @ph, @tot, @x, @cr) " +
                        "ON DUPLICATE KEY UPDATE MovieId = VALUES(MovieId), MovieTitle = VALUES(MovieTitle), ShowDate = VALUES(ShowDate), " +
                        "ShowTime = VALUES(ShowTime), Hall = VALUES(Hall), CustomerName = VALUES(CustomerName), Phone = VALUES(Phone), " +
                        "Total = VALUES(Total), Cancelled = VALUES(Cancelled), CreatedAt = VALUES(CreatedAt)", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@c", b.Code);
                        cmd.Parameters.AddWithValue("@mid", b.MovieId);
                        cmd.Parameters.AddWithValue("@mt", b.MovieTitle);
                        cmd.Parameters.AddWithValue("@d", b.Date.Date);
                        cmd.Parameters.AddWithValue("@t", b.Time);
                        cmd.Parameters.AddWithValue("@h", b.Hall);
                        cmd.Parameters.AddWithValue("@n", b.Name);
                        cmd.Parameters.AddWithValue("@ph", b.Phone);
                        cmd.Parameters.AddWithValue("@tot", b.Total);
                        cmd.Parameters.AddWithValue("@x", b.Cancelled ? 1 : 0);
                        cmd.Parameters.AddWithValue("@cr", b.CreatedAt);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new MySqlCommand("DELETE FROM BookingSeats WHERE BookingCode = @c", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@c", b.Code);
                        cmd.ExecuteNonQuery();
                    }
                    foreach (var seat in b.Seats)
                    {
                        using (var cmd = new MySqlCommand("INSERT INTO BookingSeats (BookingCode, Seat) VALUES (@c, @s)", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", b.Code);
                            cmd.Parameters.AddWithValue("@s", seat);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                tx.Commit();
            }
        }

        
        public static List<string> TakenSeats(int movieId, DateTime date, string time)
        {
            var list = new List<string>();
            using (var cn = Open())
            using (var cmd = new MySqlCommand(
                "SELECT s.Seat FROM BookingSeats s JOIN Bookings b ON b.Code = s.BookingCode " +
                "WHERE b.Cancelled = 0 AND b.MovieId = @m AND b.ShowDate = @d AND b.ShowTime = @t", cn))
            {
                cmd.Parameters.AddWithValue("@m", movieId);
                cmd.Parameters.AddWithValue("@d", date.Date);
                cmd.Parameters.AddWithValue("@t", time);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Convert.ToString(r[0]));
            }
            return list;
        }
    }

    
    public static class PosterHelper
    {
        private static readonly Color[][] Palette =
        {
            new[] { Color.FromArgb(91, 58, 140),  Color.FromArgb(30, 20, 60) },
            new[] { Color.FromArgb(200, 120, 40), Color.FromArgb(90, 40, 10) },
            new[] { Color.FromArgb(31, 111, 139), Color.FromArgb(10, 30, 60) },
            new[] { Color.FromArgb(180, 60, 90),  Color.FromArgb(70, 15, 40) },
            new[] { Color.FromArgb(50, 130, 80),  Color.FromArgb(10, 50, 30) }
        };

        public static Image Get(Movie m, int w, int h)
        {
            if (!string.IsNullOrEmpty(m.PosterFile))
            {
                string path = Path.Combine(DataStore.PosterDir, m.PosterFile);
                if (File.Exists(path)) using System;
                using System.Collections.Generic;
                using System.Drawing;
                using System.Drawing.Drawing2D;
                using System.IO;
                using System.Linq;
                using System.Windows.Forms;
                using MySql.Data.MySqlClient;

namespace KinoTasalbar
    {
        
        public static class DataStore
        {
            
            private const string Server = "localhost";
            private const string Port = "3306";
            private const string DbName = "kino_db";
            private const string User = "root";
            private const string Pass = "";      
                                                 

            private static string ServerConn
            {
                get { return "Server=" + Server + ";Port=" + Port + ";Uid=" + User + ";Pwd=" + Pass + ";CharSet=utf8mb4;"; }
            }
            private static string DbConn { get { return ServerConn + "Database=" + DbName + ";"; } }

            public static readonly string PosterDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "posters");

            public static List<Movie> Movies { get; private set; }
            public static List<Booking> Bookings { get; private set; }

            static DataStore()
            {
                Directory.CreateDirectory(PosterDir);
                Movies = new List<Movie>();
                Bookings = new List<Booking>();
                try
                {
                    bool isNew = EnsureDatabase();
                    if (isNew)
                    {
                        Movies = Seed();
                        SaveMovies();
                    }
                    LoadAll();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "MySQL сервертэй холбогдож чадсангүй.\n\n" +
                        "1) XAMPP дээр MySQL-ийг Start хийсэн эсэхийг шалгана уу.\n" +
                        "2) DataStore.cs дээрх User, Pass зөв эсэхийг шалгана уу.\n\n" +
                        "Алдаа: " + ex.Message,
                        "Өгөгдлийн сангийн алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Environment.Exit(1);
                }
            }

            private static MySqlConnection Open()
            {
                var cn = new MySqlConnection(DbConn);
                cn.Open();
                return cn;
            }

            private static void Exec(MySqlConnection cn, string sql)
            {
                using (var cmd = new MySqlCommand(sql, cn))
                    cmd.ExecuteNonQuery();
            }

            
            private static bool EnsureDatabase()
            {
                bool exists;
                using (var cn = new MySqlConnection(ServerConn))
                {
                    cn.Open();
                    Exec(cn, "CREATE DATABASE IF NOT EXISTS `" + DbName + "` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci");
                    using (var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @db AND LOWER(table_name) = 'movies'", cn))
                    {
                        cmd.Parameters.AddWithValue("@db", DbName);
                        exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }

                using (var cn = Open())
                {
                    Exec(cn, @"CREATE TABLE IF NOT EXISTS Movies (
                    Id          INT NOT NULL PRIMARY KEY,
                    Title       VARCHAR(150) NOT NULL,
                    Genre       VARCHAR(80),
                    Minutes     INT,
                    Age         VARCHAR(10),
                    Price       INT,
                    PosterFile  VARCHAR(100)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");

                    Exec(cn, @"CREATE TABLE IF NOT EXISTS Bookings (
                    Code          VARCHAR(20) NOT NULL PRIMARY KEY,
                    MovieId       INT NOT NULL,
                    MovieTitle    VARCHAR(150),
                    ShowDate      DATE NOT NULL,
                    ShowTime      VARCHAR(5) NOT NULL,
                    Hall          VARCHAR(50),
                    CustomerName  VARCHAR(100),
                    Phone         VARCHAR(20),
                    Total         INT,
                    Cancelled     TINYINT(1) NOT NULL DEFAULT 0,
                    CreatedAt     DATETIME,
                    INDEX idx_show (MovieId, ShowDate, ShowTime)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");

                    Exec(cn, @"CREATE TABLE IF NOT EXISTS BookingSeats (
                    BookingCode  VARCHAR(20) NOT NULL,
                    Seat         VARCHAR(5) NOT NULL,
                    PRIMARY KEY (BookingCode, Seat),
                    CONSTRAINT fk_seat_booking FOREIGN KEY (BookingCode) REFERENCES Bookings(Code) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci");
                }
                return !exists;
            }

            private static List<Movie> Seed()
            {
                return new List<Movie>
            {
                new Movie { Id = 1, Title = "Сүүдэрт хот",  Genre = "Триллер",     Minutes = 118, Age = "16+", Price = 12000 },
                new Movie { Id = 2, Title = "Алтан говь",   Genre = "Адал явдал",  Minutes = 104, Age = "12+", Price = 14000 },
                new Movie { Id = 3, Title = "Од руу аялал", Genre = "Уран зөгнөл", Minutes = 132, Age = "6+",  Price = 16000 },
                new Movie { Id = 4, Title = "Хайрын зун",   Genre = "Романтик",    Minutes = 96,  Age = "12+", Price = 12000 }
            };
            }

            private static string Str(MySqlDataReader r, int i) { return r.IsDBNull(i) ? "" : Convert.ToString(r[i]); }
            private static int Int(MySqlDataReader r, int i) { return r.IsDBNull(i) ? 0 : Convert.ToInt32(r[i]); }
            private static DateTime Dt(MySqlDataReader r, int i) { return r.IsDBNull(i) ? DateTime.Now : Convert.ToDateTime(r[i]); }

            
            private static void LoadAll()
            {
                var movies = new List<Movie>();
                var bookings = new List<Booking>();
                var byCode = new Dictionary<string, Booking>();

                using (var cn = Open())
                {
                    using (var cmd = new MySqlCommand("SELECT Id, Title, Genre, Minutes, Age, Price, PosterFile FROM Movies ORDER BY Id", cn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            movies.Add(new Movie
                            {
                                Id = Int(r, 0),
                                Title = Str(r, 1),
                                Genre = Str(r, 2),
                                Minutes = Int(r, 3),
                                Age = Str(r, 4),
                                Price = Int(r, 5),
                                PosterFile = Str(r, 6)
                            });

                    using (var cmd = new MySqlCommand(
                        "SELECT Code, MovieId, MovieTitle, ShowDate, ShowTime, Hall, CustomerName, Phone, Total, Cancelled, CreatedAt FROM Bookings", cn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var b = new Booking
                            {
                                Code = Str(r, 0),
                                MovieId = Int(r, 1),
                                MovieTitle = Str(r, 2),
                                Date = Dt(r, 3).Date,
                                Time = Str(r, 4),
                                Hall = Str(r, 5),
                                Name = Str(r, 6),
                                Phone = Str(r, 7),
                                Total = Int(r, 8),
                                Cancelled = Int(r, 9) == 1,
                                CreatedAt = Dt(r, 10)
                            };
                            bookings.Add(b);
                            byCode[b.Code] = b;
                        }

                    using (var cmd = new MySqlCommand("SELECT BookingCode, Seat FROM BookingSeats ORDER BY Seat", cn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            Booking b;
                            if (byCode.TryGetValue(Str(r, 0), out b)) b.Seats.Add(Str(r, 1));
                        }
                }
                Movies = movies;
                Bookings = bookings;
            }

            
            public static void SaveMovies()
            {
                using (var cn = Open())
                using (var tx = cn.BeginTransaction())
                {
                    foreach (var m in Movies)
                    {
                        using (var cmd = new MySqlCommand(
                            "INSERT INTO Movies (Id, Title, Genre, Minutes, Age, Price, PosterFile) " +
                            "VALUES (@id, @t, @g, @m, @a, @p, @f) " +
                            "ON DUPLICATE KEY UPDATE Title = VALUES(Title), Genre = VALUES(Genre), Minutes = VALUES(Minutes), " +
                            "Age = VALUES(Age), Price = VALUES(Price), PosterFile = VALUES(PosterFile)", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", m.Id);
                            cmd.Parameters.AddWithValue("@t", m.Title);
                            cmd.Parameters.AddWithValue("@g", m.Genre);
                            cmd.Parameters.AddWithValue("@m", m.Minutes);
                            cmd.Parameters.AddWithValue("@a", m.Age);
                            cmd.Parameters.AddWithValue("@p", m.Price);
                            cmd.Parameters.AddWithValue("@f", m.PosterFile ?? "");
                            cmd.ExecuteNonQuery();
                        }
                    }
                    string ids = Movies.Count == 0 ? "-1" : string.Join(",", Movies.Select(x => x.Id));
                    using (var cmd = new MySqlCommand("DELETE FROM Movies WHERE Id NOT IN (" + ids + ")", cn, tx))
                        cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }

            
            public static void SaveBookings()
            {
                using (var cn = Open())
                using (var tx = cn.BeginTransaction())
                {
                    foreach (var b in Bookings)
                    {
                        using (var cmd = new MySqlCommand(
                            "INSERT INTO Bookings (Code, MovieId, MovieTitle, ShowDate, ShowTime, Hall, CustomerName, Phone, Total, Cancelled, CreatedAt) " +
                            "VALUES (@c, @mid, @mt, @d, @t, @h, @n, @ph, @tot, @x, @cr) " +
                            "ON DUPLICATE KEY UPDATE MovieId = VALUES(MovieId), MovieTitle = VALUES(MovieTitle), ShowDate = VALUES(ShowDate), " +
                            "ShowTime = VALUES(ShowTime), Hall = VALUES(Hall), CustomerName = VALUES(CustomerName), Phone = VALUES(Phone), " +
                            "Total = VALUES(Total), Cancelled = VALUES(Cancelled), CreatedAt = VALUES(CreatedAt)", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", b.Code);
                            cmd.Parameters.AddWithValue("@mid", b.MovieId);
                            cmd.Parameters.AddWithValue("@mt", b.MovieTitle);
                            cmd.Parameters.AddWithValue("@d", b.Date.Date);
                            cmd.Parameters.AddWithValue("@t", b.Time);
                            cmd.Parameters.AddWithValue("@h", b.Hall);
                            cmd.Parameters.AddWithValue("@n", b.Name);
                            cmd.Parameters.AddWithValue("@ph", b.Phone);
                            cmd.Parameters.AddWithValue("@tot", b.Total);
                            cmd.Parameters.AddWithValue("@x", b.Cancelled ? 1 : 0);
                            cmd.Parameters.AddWithValue("@cr", b.CreatedAt);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new MySqlCommand("DELETE FROM BookingSeats WHERE BookingCode = @c", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", b.Code);
                            cmd.ExecuteNonQuery();
                        }
                        foreach (var seat in b.Seats)
                        {
                            using (var cmd = new MySqlCommand("INSERT INTO BookingSeats (BookingCode, Seat) VALUES (@c, @s)", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@c", b.Code);
                                cmd.Parameters.AddWithValue("@s", seat);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    tx.Commit();
                }
            }

            
            public static List<string> TakenSeats(int movieId, DateTime date, string time)
            {
                var list = new List<string>();
                using (var cn = Open())
                using (var cmd = new MySqlCommand(
                    "SELECT s.Seat FROM BookingSeats s JOIN Bookings b ON b.Code = s.BookingCode " +
                    "WHERE b.Cancelled = 0 AND b.MovieId = @m AND b.ShowDate = @d AND b.ShowTime = @t", cn))
                {
                    cmd.Parameters.AddWithValue("@m", movieId);
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    cmd.Parameters.AddWithValue("@t", time);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(Convert.ToString(r[0]));
                }
                return list;
            }
        }

        
        public static class PosterHelper
        {
            private static readonly Color[][] Palette =
            {
            new[] { Color.FromArgb(91, 58, 140),  Color.FromArgb(30, 20, 60) },
            new[] { Color.FromArgb(200, 120, 40), Color.FromArgb(90, 40, 10) },
            new[] { Color.FromArgb(31, 111, 139), Color.FromArgb(10, 30, 60) },
            new[] { Color.FromArgb(180, 60, 90),  Color.FromArgb(70, 15, 40) },
            new[] { Color.FromArgb(50, 130, 80),  Color.FromArgb(10, 50, 30) }
        };

            public static Image Get(Movie m, int w, int h)
            {
                if (!string.IsNullOrEmpty(m.PosterFile))
                {
                    string path = Path.Combine(DataStore.PosterDir, m.PosterFile);
                    if (File.Exists(path))
                    {
                        try
                        {
                            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                            using (var img = Image.FromStream(fs))
                                return new Bitmap(img, w, h);
                        }
                        catch { }
                    }
                }
                return Placeholder(m, w, h);
            }

            private static Image Placeholder(Movie m, int w, int h)
            {
                var c = Palette[Math.Abs(m.Id) % Palette.Length];
                var bmp = new Bitmap(w, h);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    using (var br = new LinearGradientBrush(new Rectangle(0, 0, w, h), c[0], c[1], 90f))
                        g.FillRectangle(br, 0, 0, w, h);
                    using (var f = new Font("Segoe UI", Math.Max(9f, w / 9f), FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString(m.Title, f, Brushes.White, new RectangleF(6, 6, w - 12, h - 12), sf);
                }
                return bmp;
            }
        }
    }
                {
                    try
                    {
                        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                        using (var img = Image.FromStream(fs))
                            return new Bitmap(img, w, h);
                    }
                    catch { }
                }
            }
            return Placeholder(m, w, h);
        }

        private static Image Placeholder(Movie m, int w, int h)
        {
            var c = Palette[Math.Abs(m.Id) % Palette.Length];
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, w, h), c[0], c[1], 90f))
                    g.FillRectangle(br, 0, 0, w, h);
                using (var f = new Font("Segoe UI", Math.Max(9f, w / 9f), FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(m.Title, f, Brushes.White, new RectangleF(6, 6, w - 12, h - 12), sf);
            }
            return bmp;
        }
    }
}