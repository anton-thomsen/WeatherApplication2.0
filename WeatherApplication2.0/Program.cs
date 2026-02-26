using System.Text.Json;
using Microsoft.EntityFrameworkCore;

bool shouldExit = false;

Console.Clear();
Console.WriteLine(
    "Welcome to the Weather Application\nHere you can find the weather from all around the world and compare the Hottest and the Coldest places."
);
Thread.Sleep(3000);

do
{
    Console.Clear();
    Console.WriteLine("--Menu Selector--");
    Console.WriteLine("1. List of your cities");
    Console.WriteLine("2. Add City to your list");
    Console.WriteLine("3. Remove City from your list");
    Console.WriteLine("4. Exit Application");

    string? menuInput = Console.ReadLine();

    switch (menuInput)
    {
        // See the Cities and their temperature.
        case "1":
            Console.Clear();
            using (var db = new WeatherContext())
            {
                Console.WriteLine("How would you like to order the list? By [H]ottest place or by [C]oldest place!");
                string? sortInput = Console.ReadLine()?.ToLower();
                Console.WriteLine("Fetching cities...");
                
                List<CityWeatherEntity> sortedCities;
                
                // This code let's the user sort by hottest or coldest.
                if (sortInput == "h" || sortInput == "hottest")
                { 
                    sortedCities = db.cities.OrderByDescending(c => c.Temp).ToList();
                }
                else if (sortInput == "c" || sortInput == "coldest")
                {
                    sortedCities = db.cities.OrderBy(c => c.Temp).ToList();
                }
                else
                {
                    Console.WriteLine($"Failed to sort by {sortInput}");
                    sortedCities = db.cities.ToList();
                }
                    
                // This checks if there are any Cities in the Database
                if (sortedCities.Count == 0)
                {
                    Console.WriteLine("No cities found!");
                }
                else
                {
                    Console.WriteLine($"Found {sortedCities.Count} cities");

                    // This writes out all the cities in the Database.
                    foreach (var city in sortedCities)
                    {
                        Console.WriteLine(
                            $"City: {city.Name}, Temperature: {city.Temp} °C, Date and Time Checked: {city.DateChecked}");
                    }
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadLine();
            }
            break;
        // Add City Weather
        case "2":
            Console.Clear();
            Console.WriteLine("What City do you want to add?");
            string? cityInput = Console.ReadLine();

            if (!string.IsNullOrEmpty(cityInput))
            {
                // This gets the weather from the API 
                Console.WriteLine("Searching...");
                string? json = await WeatherApi.GetWeather(cityInput);

                if (!string.IsNullOrEmpty(json))
                {
                    // This translates the text from camelCase to PascalCase
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    // This translates the JSON syntax (text) to C# syntax (object).
                    WeatherResponse? weatherData = JsonSerializer.Deserialize<WeatherResponse>(json, options);
                    if (weatherData != null)
                    {
                        // Showing what we found from the search
                        Console.WriteLine($"Found: {weatherData.Name}, {weatherData.Main.Temp}°C");
                        Console.WriteLine("Putting the data in to the Database...");
                        Thread.Sleep(3000);

                        // This puts the data we got in a db object
                        var newCity = new CityWeatherEntity()
                        {
                            Name = weatherData.Name,
                            Temp = weatherData.Main.Temp,
                            DateChecked = DateTime.Now
                        };

                        // This takes the db object and saves it to the Database
                        using (var db = new WeatherContext())
                        {
                            db.Database.EnsureCreated();

                            db.cities.Add(newCity);
                            db.SaveChanges();
                        }
                        Console.WriteLine("Successfully saved to Database!");

                    }
                    else
                    {
                        Console.WriteLine("City not found!");
                    }

                    Console.WriteLine("Press any key to continue...");
                    Console.ReadLine();
                }
            }
            break;
        // Remove City Weather
        case "3":
            Console.Clear();
            // This basically says we want data in the WeatherContext way.
            using (var db = new WeatherContext())
            {
                // This shows the Cities and their ID number.
                // I choose this because I tried doing names first but there would be a problem when writing Boras instead of Borås.
                Console.WriteLine("Your saved Cities:");
                var allCities = db.cities.ToList();
                foreach (var c in allCities)
                {
                    Console.WriteLine($"[{c.Id}], {c.Name}");
                }
                
                // This will delete the City that the user types.
                Console.WriteLine("Whats the ID of the City you want to remove?");
                string? inputId = Console.ReadLine();
                if (int.TryParse(inputId, out int idToRemove))
                {
                    // The FirstOrDefault either returns the City or returns null if the City isn't found in the Database.
                    var cityToDelete = db.cities.FirstOrDefault(c => c.Id == idToRemove);

                    // This deletes the City
                    if (cityToDelete != null)
                    {
                        db.cities.Remove(cityToDelete);
                        db.SaveChanges();
                        Console.WriteLine("Successfully removed city from database!");
                    }
                    else
                    {
                        Console.WriteLine("City ID not found.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input!");
                }
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadLine();
            break;
        // Exit Application
        case "4":
            Console.Clear();
            Console.WriteLine("Thanks for Visiting :)");
            shouldExit = true;
            break;
    }
} while (!shouldExit);



// ------ Classes start here -------

// This class is the class that gets the connection from the weather API that we have. 
class WeatherApi
{
    // This opens the connection to the internet so we can get the API data.
    static HttpClient client = new HttpClient();
    // This is the Api Key that was generated from a free resource on openweathermap.org.
    private static readonly string apiKey = Secrets.ApiKey;

    // This method gets the City Weather from the Api
    public static async Task<string?> GetWeather(string cityName)
    {
        // This is like a template to reach the right city data.
        string url = $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={apiKey}&units=metric";

        HttpResponseMessage response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();
            return json;
        }
        // This would throw an error if the API would not 
        else
        {
            Console.WriteLine(response.StatusCode);
            return null;
        }


        // I'm pretty sure this code does nothing but keeping it just to make sure for the first run.
        // string jsonResponse = await response.Content.ReadAsStringAsync();
        // return jsonResponse;
    }
}


// This code is to get the data from the JSON file to C# code
public class MainData
{
    public double Temp { get; set; }
}

public class WeatherResponse
{
    public MainData Main { get; set; }
    public string Name { get; set; }
}

// This data is to get the data from the JSON format to the format that we want to store it in the DB.
public class CityWeatherEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Temp { get; set; }
    public DateTime DateChecked { get; set; } 
}

// Database context, This data makes the connection between our code and the database.
public class WeatherContext : DbContext
{
    public DbSet<CityWeatherEntity> cities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = Secrets.ConnectionString;
        
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }
}