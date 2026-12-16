public class Album
{
    private string _title = string.Empty;
    public string Title
    {
        get
        {
            return _title;
        }
        set
        {
            if (IsValidTitle(value))
            {
                _title = value;
            }
        }
    }
    public string Artist { get; set; } = string.Empty;
    private int _releaseYear;
    public int ReleaseYear
    {
        get
        {
            return _releaseYear;
        }
        set
        {
            if (IsValidReleaseYear(value))
            {
                _releaseYear = value;
            }
        }
    }
    public string Genre { get; set; } = string.Empty;

    public Album(string title, string artist, int releaseYear, string genre)
    {
        Title = title;
        Artist = artist;
        ReleaseYear = releaseYear;
        Genre = genre;

        AlbumCount++;
    }

    public Album(string title, string artist)
        : this(title, artist, DateTime.Now.Year, "Unknown")
    {
    }

    public int GetAge()
    {
        return DateTime.Now.Year - ReleaseYear;
    }

    public string GetClassification()
    {
        if (ReleaseYear >= 2020)
        {
            return "Modern album";
        }
        else if (ReleaseYear >= 2000)
        {
            return "Recent album";
        }
        else if (ReleaseYear >= 1990)
        {
            return "Classic album";
        }
        else
        {
            return "Old classic";
        }
    }

    public string GetDescription()
    {
        return $"Title: {Title}\nArtist: {Artist}\nYear: {ReleaseYear}\nGenre: {Genre}\nAge: {GetAge()}\nClassification: {GetClassification()}\n";
    }

    public static int AlbumCount { get; private set;} = 0;

    public static bool IsValidReleaseYear(int releaseYear)
        => releaseYear >= 1900 && releaseYear <= DateTime.Now.Year;

    public static bool IsValidTitle(string? title)
        => !string.IsNullOrWhiteSpace(title);
}
