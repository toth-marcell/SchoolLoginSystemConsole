using System.Collections.Immutable;
using System.Threading.Tasks;
using SchoolLoginSystemConsole;

API API = new("http://localhost:3000/api");

MenuOption[] menuOptions = [
            new("Tantárgyak listázása", async () => { Console.WriteLine(string.Join(", ", (await API.GetSubjects()).Select(x => x.Name))); }),
            new("Tantárgy hozzáadása", AddSubject),
            new("ABC legelején lévő tantárgy", async() => { Console.WriteLine($"ABC legelején lévő tantárgy: {(await API.GetSubjects()).Select(x=>x.Name).ToImmutableSortedSet().First()}"); }),
            new("ABC legvégén lévő tantárgy", async() => { Console.WriteLine($"ABC legvégén lévő tantárgy: {(await API.GetSubjects()).Select(x=>x.Name).ToImmutableSortedSet().Last()}"); }),
            new("Tantárgy törlése", DeleteSubject),
            new("Kilépés", () => { Environment.Exit(0); return Task.CompletedTask; })
        ];
List<int> numbersList = [];
Random rng = new();

for (int i = 0; i < 10; i++) numbersList.Add(rng.Next(1, 10));
while (true) await ShowMenu();

async Task ShowMenu()
{
    for (int i = 0; i < menuOptions.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {menuOptions[i].Name}");
    }
    Console.Write("Válassz: ");
    if (int.TryParse(Console.ReadLine(), out int chosenNumber) && chosenNumber > 0 && chosenNumber <= menuOptions.Length)
    {
        await menuOptions[chosenNumber - 1].Execute();
    }
    else Console.WriteLine("\nHelytelen szám!");
    Console.WriteLine();
}
async Task AddSubject()
{
    Console.Write("Név: ");
    string? input = Console.ReadLine();
    if (input == null || input == "") Console.WriteLine("Nem lehet üres név!");
    else Console.WriteLine((await API.AddSubject(input)).Msg);
}
async Task DeleteSubject()
{
    Console.Write("ID: ");
    string? input = Console.ReadLine();
    if (input != null && int.TryParse(input, out int id)) Console.WriteLine((await API.DeleteSubject(id)).Msg);
    else Console.WriteLine("Helytelen szám!");
}
struct MenuOption(string name, Func<Task> execute)
{
    public string Name { get; set; } = name;
    public Func<Task> Execute { get; set; } = execute;
}
