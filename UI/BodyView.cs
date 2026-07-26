using System.Diagnostics;
using System.Text.Json;
using Spectre.Console;

namespace pst.UI;

public class BodyView
{
    public static string? EditBody(string? currentBody)
    {
        while (true)
        {
            AnsiConsole.Clear();
            MainView.RenderHeader();

            var statusText = string.IsNullOrWhiteSpace(currentBody)
                ? "[dim]No active configuration.[/]"
                : $"[bold green]Payload active ({currentBody.Length} chars)[/]";

            AnsiConsole.Write(
                new Panel(new Markup(statusText))
                    .Header("[bold cyan] ── JSON BODY EDITOR ── [/]")
                    .Border(BoxBorder.Rounded)
                    .Expand());

            if (!string.IsNullOrWhiteSpace(currentBody))
            {
                AnsiConsole.WriteLine();
                try
                {
                    var json = new Spectre.Console.Json.JsonText(currentBody);
                    AnsiConsole.Write(new Panel(json).Header("[dim]Current Preview[/]").Expand());
                }
                catch
                {
                    AnsiConsole.Write(new Panel(new Text(currentBody)).Header("[yellow]Raw Text[/]").Expand());
                }
            }

            AnsiConsole.WriteLine();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose Edit Method:")
                    .AddChoices(
                        "✎ Open in System Editor ($EDITOR / nano)",
                        "🗑 Clear Payload",
                        "<- Back to Workspace"
                    ));

            switch (choice)
            {
                case "✎ Open in System Editor ($EDITOR / nano)":
                    currentBody = OpenExternalEditor(currentBody);
                    break;

                case "🗑 Clear Payload":
                    currentBody = null;
                    break;

                case "<- Back to Workspace":
                    return string.IsNullOrWhiteSpace(currentBody) ? null : currentBody;
            }
        }
    }

    private static string? OpenExternalEditor(string? initialContent)
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"pst_body_{Guid.NewGuid():N}.json");
        File.WriteAllText(tempFile, initialContent ?? "{\n  \n}");

        var editor = Environment.GetEnvironmentVariable("EDITOR") ??
                     Environment.GetEnvironmentVariable("VISUAL");

        string arguments = tempFile;

        if (string.IsNullOrEmpty(editor))
        {
            // open up nano, we dont do vim lol
            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                editor = File.Exists("/usr/bin/nano") ? "nano" : "vi";
            }
            else
            {
                editor = "notepad";
            }
        }

        if (editor.Contains("nano"))
        {
            arguments = $"--saveonexit \"{tempFile}\"";
        }

        try
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = editor,
                Arguments = arguments,
                UseShellExecute = true
            };

            var process = Process.Start(processInfo);
            process?.WaitForExit();

            var updatedContent = File.ReadAllText(tempFile);

            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }

            return string.IsNullOrWhiteSpace(updatedContent) ? null : updatedContent.Trim();
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]× Could not launch editor ({editor}):[/] {Markup.Escape(ex.Message)}");
            AnsiConsole.Prompt(new TextPrompt<string>("Press [green]Enter[/] to continue...").AllowEmpty());
            return initialContent;
        }
    }
}
