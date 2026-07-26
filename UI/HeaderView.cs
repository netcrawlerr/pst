using Spectre.Console;

namespace pst.UI;

public class HeaderView
{
    public static void ManageHeaders(Dictionary<string, string> headers)
    {
        while (true)
        {
            AnsiConsole.Clear();
            MainView.RenderHeader();

            var table = new Table().Expand().Border(TableBorder.Rounded);
            table.AddColumn("[bold cyan]Header Key[/]");
            table.AddColumn("[bold cyan]Value[/]");

            if (headers.Count == 0)
            {
                table.AddRow("[dim]No headers set[/]", "[dim]-[/]");
            }
            else
            {
                foreach (var (key, value) in headers)
                {
                    table.AddRow(key, value);
                }
            }

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Header Options:")
                    .AddChoices("Add Header", "Remove Header", "Clear All Headers", "<- Back to Menu"));

            switch (choice)
            {
                case "Add Header":
                    var key = AnsiConsole.Ask<string>("Header [green]Key[/] (e.g. Authorization):");
                    var val = AnsiConsole.Ask<string>("Header [green]Value[/] (e.g. Bearer token...):");
                    headers[key] = val;
                    break;

                case "Remove Header":
                    if (headers.Count == 0) break;
                    var toRemove = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("Select header to remove:")
                            .AddChoices(headers.Keys));
                    headers.Remove(toRemove);
                    break;

                case "Clear All Headers":
                    headers.Clear();
                    break;

                case "<- Back to Menu":
                    return;
            }
        }
    }
}