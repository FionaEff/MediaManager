bool isRunning = true;

Album album1 = new Album("Ascension", "Paradise Lost", 2025, "Death Doom Metal");
Album album2 = new Album("Borderland", "Amorphis", 2025, "Melodic Death Metal");
Album album3 = new Album("Cyberpunk", "Billy Idol");

while (isRunning)
{
    string? selection = ShowMenu();

    Console.WriteLine();

    switch (selection)
    {
        case "1":
            Console.WriteLine("Add album selected.");
            AddAlbum();
            break;

        case "2":
            Console.WriteLine("Show albums selected.");
            ShowAlbums();
            break;

        case "3":
            Console.WriteLine("Search album selected.");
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

void ShowAlbums()
{
    Console.WriteLine(album1.GetDescription());
    Console.WriteLine(album2.GetDescription());
    Console.WriteLine(album3.GetDescription());

    Console.WriteLine($"Albums created: {Album.AlbumCount}");

    Console.WriteLine(Album.IsValidReleaseYear(2025));
    Console.WriteLine(Album.IsValidReleaseYear(1800));
    Console.WriteLine(Album.IsValidReleaseYear(3000));

    Console.WriteLine(Album.IsValidTitle("Ascension"));
    Console.WriteLine(Album.IsValidTitle(""));
    Console.WriteLine(Album.IsValidTitle(null));
    Console.WriteLine(Album.IsValidTitle("   "));
}

void AddAlbum()
{
    Console.WriteLine("Enter release year: ");

    string? input = Console.ReadLine();
}
