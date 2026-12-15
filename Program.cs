bool isRunning = true;
string genre = "Death Doom Metal";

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
            ShowAlbums(genre);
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

void ShowAlbums(string genre)
{
    if (genre == "Metal" || genre == "Death Doom Metal")
    {
        Console.WriteLine("Metal collection");
    }
    else
    {
        Console.WriteLine("Other collection");
    }
}

void AddAlbum()
{
    Console.WriteLine("Enter release year: ");

    string? input = Console.ReadLine();

    if (int.TryParse(input, out int releaseYear))
    {
        Console.WriteLine(ClassifyAlbum(releaseYear));
    }
    else
    {
        Console.WriteLine("Invalid year!");
    }

    
}

string ClassifyAlbum(int releaseYear)
{
    if (releaseYear >= 2020)
    {
        return "Modern album";
    }
    else if (releaseYear >= 2000)
    {
        return "Recent album";
    }
    else if (releaseYear >= 1990)
    {
        return "Classic album";
    }
    else
    {
        return "Old classic";
    }
}