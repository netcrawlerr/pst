using pst.Core;
using pst.Storage;
using pst.UI;
using Spectre.Console;

var engine = new HttpEngine();
var historyManager = new HistoryManager();

var activeHeaders = new Dictionary<string, string>();
string lastUrl = "https://jsonplaceholder.typicode.com/todos/1";
string lastMethod = "GET";
string? lastBody = null;

while (true)
{
    MainView.RenderHeader();

    var infoGrid = new Grid().AddColumn().AddColumn();
    infoGrid.AddRow("[bold grey70]Method:[/]", $"[bold green1]{Markup.Escape(lastMethod)}[/]");
    infoGrid.AddRow("[bold grey70]Target Endpoint:[/]", $"[bold yellow]{Markup.Escape(lastUrl)}[/]");
    infoGrid.AddRow("[bold grey70]Headers Configured:[/]", $"[cyan]{activeHeaders.Count} active[/]");
    infoGrid.AddRow("[bold grey70]Payload Body:[/]", string.IsNullOrEmpty(lastBody) ? "[dim]None[/]" : $"[magenta]{lastBody.Length} chars[/]");

    AnsiConsole.Write(
        new Panel(infoGrid)
            .Header("[bold cyan] ── ACTIVE REQUEST ── [/]")
            .Border(BoxBorder.Heavy)
            .BorderStyle(new Style(Color.DarkTurquoise))
            .Expand());

    AnsiConsole.WriteLine();

    var action = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold grey85]Select Action:[/]")
            .AddChoices(
                "▶ Make Request",
                "⚙ Edit URL & Method",
                "≡ Manage Headers",
                "✎ Edit JSON Body",
                "⎘ Copy Request as cURL",
                "⟲ View History",
                "× Exit pst"
            ));

    switch (action)
    {
        case "▶ Make Request":
            var request = new RequestModel
            {
                Method = new HttpMethod(lastMethod),
                Url = lastUrl,
                Headers = new Dictionary<string, string>(activeHeaders),
                Body = lastBody
            };

            ResponseModel response = null!;

            AnsiConsole.WriteLine();
            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Aesthetic)
                .StartAsync($"Making [bold cyan]{lastMethod}[/] request to endpoint...", async _ =>
                {
                    response = await engine.ExecuteAsync(request);
                });

            MainView.RenderResponse(response, request);
            await historyManager.SaveAsync(request);
            break;

        case "⚙ Edit URL & Method":
            lastMethod = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select [green]HTTP Method[/]:")
                    .AddChoices("GET", "POST", "PUT", "DELETE", "PATCH"));

            lastUrl = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter [green]URL[/]:")
                    .DefaultValue(lastUrl));
            break;

        case "≡ Manage Headers":
            HeaderView.ManageHeaders(activeHeaders);
            break;

        case "✎ Edit JSON Body":
            lastBody = BodyView.EditBody(lastBody);
            break;

        case "⎘ Copy Request as cURL":
            var reqForCurl = new RequestModel
            {
                Method = new HttpMethod(lastMethod),
                Url = lastUrl,
                Headers = new Dictionary<string, string>(activeHeaders),
                Body = lastBody
            };
            var generatedCurl = CurlExporter.ToCurl(reqForCurl);
            if (ClipboardUtility.CopyToClipboard(generatedCurl))
            {
                AnsiConsole.MarkupLine("[bold green]✔ cURL string copied to clipboard![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]cURL command:[/]");
                AnsiConsole.WriteLine(generatedCurl);
            }
            AnsiConsole.Prompt(new TextPrompt<string>("Press [green]Enter[/] to return...").AllowEmpty());
            break;

        case "⟲ View History":
            var history = await historyManager.LoadAsync();
            var chosenRequest = MainView.SelectFromHistory(history);
            if (chosenRequest != null)
            {
                lastMethod = chosenRequest.Method.Method;
                lastUrl = chosenRequest.Url;
                activeHeaders = new Dictionary<string, string>(chosenRequest.Headers);
                lastBody = chosenRequest.Body;
            }
            break;

        case "× Exit pst":
            AnsiConsole.MarkupLine("[cyan]pst process terminated.[/]");
            return;
    }
}