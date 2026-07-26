using pst.Core;
using Spectre.Console;
using Spectre.Console.Json;

namespace pst.UI;

public class MainView
{
    public static void RenderHeader()
    {
        AnsiConsole.Clear();

        var title = new FigletText("P S T")
            .LeftJustified()
            .Color(Color.Cyan1);

        var subHeader = new Rule("[bold grey70]▸ TERMINAL HTTP CLIENT[/]")
            .LeftJustified()
            .RuleStyle("grey30");

        AnsiConsole.Write(title);
        AnsiConsole.Write(subHeader);
        AnsiConsole.WriteLine();
    }

    public static void RenderResponse(ResponseModel response, RequestModel activeRequest)
    {
        var statusColor = response.IsSuccess ? "green1" : "red1";

        var grid = new Grid()
            .AddColumn(new GridColumn().NoWrap())
            .AddColumn();

        grid.AddRow("[grey70]Status Code:[/]", $"[{statusColor}]({(int)response.StatusCode}) {response.StatusCode}[/]");
        grid.AddRow("[grey70]Latency:[/]", $"[yellow]{response.ElapsedTime.TotalMilliseconds:F0} ms[/]");
        grid.AddRow("[grey70]Headers:[/]", $"[cyan]{response.Headers.Count} received[/]");

        AnsiConsole.Write(
            new Panel(grid)
                .Header("[bold cyan] ── RESPONSE OVERVIEW ── [/]")
                .Border(BoxBorder.Double)
                .BorderStyle(new Style(Color.Grey39))
                .Expand());

        if (!string.IsNullOrWhiteSpace(response.Body))
        {
            AnsiConsole.WriteLine();

            try
            {
                var json = new JsonText(response.Body);
                AnsiConsole.Write(
                    new Panel(json)
                        .Header("[bold magenta] ── (JSON) ── [/]")
                        .Border(BoxBorder.Heavy)
                        .BorderStyle(new Style(Color.SteelBlue))
                        .Expand());
            }
            catch
            {
                AnsiConsole.Write(
                    new Panel(new Spectre.Console.Text(response.Body))
                        .Header("[bold magenta] ── (RAW) ── [/]")
                        .Border(BoxBorder.Heavy)
                        .BorderStyle(new Style(Color.SteelBlue))
                        .Expand());
            }
        }

        AnsiConsole.WriteLine();

        var action = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold grey70]Response Actions:[/]")
                .AddChoices(
                    "║ Copy to Clipboard",
                    "║ Copy as cURL Command",
                    "║ Save to File",
                    "« Return to Blueprint"
                ));

        switch (action)
        {
            case "║ Copy to Clipboard":
                if (ClipboardUtility.CopyToClipboard(response.Body))
                    AnsiConsole.MarkupLine("[bold green]✔ Response payload copied to system clipboard![/]");
                else
                    AnsiConsole.MarkupLine("[bold red]× Failed to access system clipboard (ensure xclip/xsel or clip is installed).[/]");
                break;

            case "║ Copy as cURL Command":
                var curlStr = CurlExporter.ToCurl(activeRequest);
                if (ClipboardUtility.CopyToClipboard(curlStr))
                {
                    AnsiConsole.MarkupLine("[bold green]✔ cURL command copied to clipboard![/]");
                    AnsiConsole.Write(new Panel(new Spectre.Console.Text(curlStr)).Header("Generated cURL").Expand());
                }
                else
                {
                    AnsiConsole.MarkupLine("[bold yellow]cURL Command Generated:[/]");
                    AnsiConsole.WriteLine(curlStr);
                }
                break;

            case "║ Save to File":
                var fileName = AnsiConsole.Ask<string>("Enter output filename:", "response.json");
                File.WriteAllText(fileName, response.Body);
                AnsiConsole.MarkupLine($"[bold green]✔ Saved response body to {Markup.Escape(fileName)}[/]");
                break;

            case "« Return to Blueprint":
                return;
        }

        AnsiConsole.Prompt(new TextPrompt<string>("Press [green]Enter[/] to return to menu...").AllowEmpty());
    }

    public static RequestModel? SelectFromHistory(List<RequestModel> history)
    {
        if (history.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No request history recorded yet.[/]");
            AnsiConsole.Prompt(new TextPrompt<string>("Press [green]Enter[/] to return...").AllowEmpty());
            return null;
        }

        var choices = history
            .Select(r => $"[[[bold green]{Markup.Escape(r.Method.Method)}[/]]] [grey70]{Markup.Escape(r.Url)}[/]")
            .ToList();

        choices.Add("« Back to Main Menu");

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold grey70]Select a request from local history:[/]")
                .PageSize(10)
                .AddChoices(choices));

        if (selected == "« Back to Main Menu") return null;

        var index = choices.IndexOf(selected);
        return history[index];
    }
}
