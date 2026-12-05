var names = new Names();
var repository = new StringsTextualRepository();
var path = new NamesFilePathBuilder().BuildFilePath();

if (File.Exists(path))
{
    Console.WriteLine("Names file already exists. Loading names.");
    List<string> stringsFromFile = repository.Read(path);
    names.AddNames(stringsFromFile);
}
else
{
    Console.WriteLine("Names file does not yet exist.");

    //let's imagine they are gvien by the user
    names.AddName("John");
    names.AddName("not a valid name");
    names.AddName("Claire");
    names.AddName("123 definitely not a valid name");

    Console.WriteLine("Saving names to a file.");
    // {names.All} Even if it doesn't have a setter,
    // it can still be modified from outside of the Names class.
    repository.Write(path, names.All);
}

Console.WriteLine(new NamesFormatter().Format(names.All));
Console.ReadKey();

class NamesValidator
{
    public bool IsValid(string name)
    {
        return name.Length >= 2 &&
               name.Length < 25 &&
               char.IsUpper(name[0]) &&
               name.All(char.IsLetter);
    }
}

class StringsTextualRepository
{
    private static readonly string s_separator = Environment.NewLine;
    public List<string> Read(string filePath)
    {
        var fileContents = File.ReadAllText(filePath);
        return fileContents.Split(s_separator).ToList();
    }

    public void Write(string filePath, List<string> strings)
    {
        File.WriteAllText(filePath, string.Join(s_separator, strings));
    }
}

class NamesFilePathBuilder
{
    public string BuildFilePath()
    {
        //we could imagine this is much more complicated,
        //for example provided by the user and validated
        return "names.txt";
    }
}

class NamesFormatter
{
    public string Format(List<string> names)
    {
        return string.Join(Environment.NewLine, names);
    }
}

class Names
{
    public List<string> All = new List<string>();
    private readonly NamesValidator _namesValidator = new NamesValidator();

    // I placed the AddNames method above the AddName method because it uses it.
    // This is the recommended order when we have one method using another.
    public void AddNames(List<string> names)
    {
        foreach (var name in names)
        {
            AddName(name);
        }
    }

    public void AddName(string name)
    {
        if (_namesValidator.IsValid(name))
        {
            All.Add(name);
        }
    }
}