bool isRunning = true;
List<Album> albums = new()
{
    new Album("Ascension", "Paradise Lost", 2025, "Death Doom Metal"),
    new Album("Borderland", "Amorphis", 2025, "Melodic Death Metal"),
    new Album("Cyberpunk", "Billy Idol")
};

while (isRunning)
{
    string? selection = ShowMenu();

    Console.WriteLine();

    switch (selection)
    {
        case "1":
            Console.WriteLine("Add album selected.");
            AddAlbum(albums);
            break;

        case "2":
            Console.WriteLine("Show albums selected.");
            ShowAlbums(albums);
            break;

        case "3":
            Console.WriteLine("Search album selected.");
            SearchAlbum(albums);
            break;

        case "4":
            Console.WriteLine("Goodbye!");
            isRunning = false;
            break;

        case "5":
            ShowAbout();
            break;

        default:
            Console.WriteLine("Invalid selection!");
            break;
    }

    Console.WriteLine();

}

string? ShowMenu()
{
    Console.WriteLine("==========================");
    Console.WriteLine("       MEDIA MANAGER");
    Console.WriteLine("==========================");

    Console.WriteLine("1. Add album");
    Console.WriteLine("2. Show albums");
    Console.WriteLine("3. Search album");
    Console.WriteLine("4. Exit");
    Console.WriteLine("5. About");

    Console.WriteLine();

    Console.Write("Choose an option: ");

    return Console.ReadLine();
}

void ShowAbout()
{
    Console.WriteLine("Media Manager - Version 0.1");
    Console.WriteLine("Developed as a C# learning project.");
}

void ShowAlbums(List<Album> albums)
{
    Console.WriteLine($"Albums Collected: {albums.Count}\n");
    foreach (Album album in albums)
    {
        Console.WriteLine(album.GetDescription());
    }
}

void AddAlbum(List<Album> albums)
{
    Console.WriteLine("Enter album title: ");
    string? title = Console.ReadLine();
    if (!Album.IsValidTitle(title))
    {
        Console.WriteLine("Invalid album title.");
        return;
    }

    Console.WriteLine("Enter artist name: ");
    string? artist = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(artist))
    {
        Console.WriteLine("Invalid artist name.");
        return;
    }

    Console.WriteLine("Enter release year: ");
    string? strReleaseYear = Console.ReadLine();
    if (int.TryParse(strReleaseYear, out int releaseYear) || !Album.IsValidReleaseYear(releaseYear))
    {
        Console.WriteLine("Invalid release year.");
        return;
    }

    Console.WriteLine("Enter genre: ");
    string? genre = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(genre))
        genre = "Unknown";

    Album newAlbum = new Album(title!, artist, releaseYear, genre);
    albums.Add(newAlbum);
    Console.WriteLine("Album successfully added.");
}

void SearchAlbum(List<Album> albums)
{
    Console.WriteLine("Enter album title to search for: ");
    string? searchTerm = Console.ReadLine();
    int found = 0;

    foreach (Album album in albums)
    {
        if (string.Equals(album.Title, searchTerm, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(album.GetDescription());
            found++;
        }
    }

    if (found == 0)
        Console.WriteLine("No album found.");
    else
        Console.WriteLine($"Albums found: {found}");
}
