using System;
using System.Collections.Generic;

namespace KinoTasalbar
{
    
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Minutes { get; set; }
        public string Age { get; set; } = "";
        public int Price { get; set; }            
        public string PosterFile { get; set; } = ""; 

        public override string ToString() => Title;
    }

    
    public class TicketType
    {
        public string Name { get; set; }
        public double Rate { get; set; }   
        public override string ToString() => Name;
    }

    
    public class Booking
    {
        public string Code { get; set; } = "";
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = "";
        public DateTime Date { get; set; }
        public string Time { get; set; } = "";
        public string Hall { get; set; } = "";
        public List<string> Seats { get; set; } = new();
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public int Total { get; set; }
        public bool Cancelled { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime ShowStart => Date.Date + TimeSpan.Parse(Time);
    }
}
