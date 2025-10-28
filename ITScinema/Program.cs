using System;
using System.Collections.Generic;
using System.Linq;

namespace ITScinema
{
    public class Seat
    {
        public int SeatNumber { get; private set; }
        public bool IsBooked { get; private set; }

        public Seat(int number)
        {
            SeatNumber = number;
            IsBooked = false;
        }

        public void Book()
        {
            if (IsBooked)
            {
                throw new InvalidOperationException("This seat is already taken!");
            }
            IsBooked = true;
        }

        public override string ToString()
        {
            return IsBooked ? "[X]" : $"[{SeatNumber}]";
        }
    }

    public class Movie
    {
        public string Title { get; private set; }
        public int Duration { get; private set; }

        public Movie(string title, int duration)
        {
            Title = title;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Title} ({Duration} mins)";
        }
    }

    public class Showtime
    {
        public Movie Movie { get; private set; }
        public string Time { get; private set; }
        public List<Seat> Seats { get; private set; }

        public Showtime(Movie movie, string time, int totalSeats = 10)
        {
            Movie = movie;
            Time = time;
            Seats = new List<Seat>();
            for (int i = 1; i <= totalSeats; i++)
            {
                Seats.Add(new Seat(i));
            }
        }

        public void ShowSeats()
        {
            Console.WriteLine("\nSeats:");
            foreach (var seat in Seats)
            {
                Console.Write(seat + " ");
            }
            Console.WriteLine();
        }

        public Seat FindSeat(int num)
        {
            foreach (var seat in Seats)
            {
                if (seat.SeatNumber == num)
                    return seat;
            }
            return null;

        }

        public override string ToString()
        {
            return $"{Movie.Title} - {Time}";
        }
    }

    public class Booking
    {
        public string Name { get; private set; }
        public Showtime Showtime { get; private set; }
        public Seat Seat { get; private set; }

        public Booking(string name, Showtime showtime, Seat seat)
        {
            Name = name;
            Showtime = showtime;
            Seat = seat;
        }

        public override string ToString()
        {
            return $"{Name} booked seat {Seat.SeatNumber} for {Showtime.Movie.Title} at {Showtime.Time}";
        }
    }

    public class Cinema
    {
        public List<Movie> Movies { get; private set; }
        public List<Showtime> Showtimes { get; private set; }
        public List<Booking> Bookings { get; private set; }

        public Cinema()
        {
            Movies = new List<Movie>();
            Showtimes = new List<Showtime>();
            Bookings = new List<Booking>();
        }

        public void AddMovie(Movie movie)
        {
            Movies.Add(movie);
        }

        public void AddShowtime(Showtime show)
        {
            Showtimes.Add(show);
        }

        public void BookSeat(string name, Showtime showtime, int seatNumber)
        {
            var seat = showtime.FindSeat(seatNumber);
            if (seat == null)
            {
                Console.WriteLine("Invalid seat number.");
                return;
            }

            if (seat.IsBooked)
            {
                Console.WriteLine("Seat already booked.");
                return;
            }

            seat.Book();
            var booking = new Booking(name, showtime, seat);
            Bookings.Add(booking);
            Console.WriteLine($"Seat {seatNumber} booked for {name}.");
        }

        public void ShowMovies()
        {
            Console.WriteLine("\nMovies:");
            for (int i = 0; i < Movies.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Movies[i]}");
            }
        }

        public void ShowShowtimes()
        {
            Console.WriteLine("\nShowtimes:");
            for (int i = 0; i < Showtimes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Showtimes[i]}");
            }
        }

        public void ShowBookings()
        {
            Console.WriteLine("\nBookings:");
            if (Bookings.Count == 0)
            {
                Console.WriteLine("No bookings yet.");
                return;
            }

            foreach (var b in Bookings)
            {
                Console.WriteLine(b);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var cinema = new Cinema();

            var m1 = new Movie("Her", 125);
            var m2 = new Movie("The Notebook", 123);
            var m3 = new Movie("Whisper of the Heart", 110);
            var m4 = new Movie("Parasite", 132);
            var m5 = new Movie("The Grand Budapest Hotel", 99);

            cinema.AddMovie(m1);
            cinema.AddMovie(m2);
            cinema.AddMovie(m3);
            cinema.AddMovie(m4);
            cinema.AddMovie(m5);

            cinema.AddShowtime(new Showtime(m1, "12:00 PM"));
            cinema.AddShowtime(new Showtime(m2, "2:00 PM"));
            cinema.AddShowtime(new Showtime(m3, "4:00 PM"));
            cinema.AddShowtime(new Showtime(m4, "6:00 PM"));
            cinema.AddShowtime(new Showtime(m5, "8:00 PM"));

            while (true)
            {
                Console.WriteLine("\n=== CINEMA BOOKING ===");
                Console.WriteLine("1. View Movies");
                Console.WriteLine("2. View Showtimes");
                Console.WriteLine("3. Book a Seat");
                Console.WriteLine("4. View Bookings");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        cinema.ShowMovies();
                        break;
                    case "2":
                        cinema.ShowShowtimes();
                        break;
                    case "3":
                        cinema.ShowShowtimes();
                        Console.Write("Pick showtime number: ");
                        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= cinema.Showtimes.Count)
                        {
                            var show = cinema.Showtimes[index - 1];
                            show.ShowSeats();

                            Console.Write("Your name: ");
                            string name = Console.ReadLine();

                            Console.Write("Seat number: ");
                            int seatNum = int.Parse(Console.ReadLine());

                            cinema.BookSeat(name, show, seatNum);
                        }
                        else
                        {
                            Console.WriteLine("Invalid showtime number.");
                        }
                        break;
                    case "4":
                        cinema.ShowBookings();
                        break;
                    case "5":
                        Console.WriteLine("Bye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }
    }
}
