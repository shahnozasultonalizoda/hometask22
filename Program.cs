using Infrastructure;

// var movie = new MovieService();

//  void Show()
// {
//     var movies = movie.GetMovies();

//     foreach (var item in movies)
//     {
//         System.Console.WriteLine(item.Id +" " + item.Title + " " + item .Director
//          + " " + item.Year + " " + item.Duration + " " + item.Genre + " " + item.Description);
//     }

// }

// Show();

// var theater = new TheaterService();
// void Show()
// {
//     var theathers = theater.GetTheaters();

//     foreach (var item in theathers)
//     {
//         System.Console.WriteLine($"{item.Id}  {item.Name}  {item.Location}  {item.Manager}  {item.Phone}    {item.Capacity}");
//     }
// }

// Show();

var screening = new ScreeningService();

void Delete()
{
    screening.DeleteScreening(2);
}

Delete();

// void Show()
// {
//     var screenings = screening.GetScreenings();

//     foreach (var item in screenings)
//     {
//         System.Console.WriteLine($"{item.Id}  {item.MovieId}   {item.AvailableSeats}");
//     }
// }

// Show();