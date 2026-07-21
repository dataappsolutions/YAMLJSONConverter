using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace YAMLJson;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ToJsonButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            JsonTextBox.Text = YamlJsonConverter.YamlToJson(YamlTextBox.Text);
            ShowStatus("Converted successfully.", isError: false);
        }
        catch (Exception ex)
        {
            ShowStatus($"Could not convert YAML to JSON: {ex.Message}", isError: true);
        }
    }

    private void ToYamlButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            YamlTextBox.Text = YamlJsonConverter.JsonToYaml(JsonTextBox.Text);
            ShowStatus("Converted successfully.", isError: false);
        }
        catch (Exception ex)
        {
            ShowStatus($"Could not convert JSON to YAML: {ex.Message}", isError: true);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        YamlTextBox.Clear();
        JsonTextBox.Clear();
        ShowStatus(string.Empty, isError: false);
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        FileKind? kind = PromptFileKind("Open");
        if (kind is null)
        {
            return;
        }

        OpenFileDialog dialog = new()
        {
            Filter = kind == FileKind.Yaml
                ? "YAML files (*.yaml;*.yml)|*.yaml;*.yml|All files (*.*)|*.*"
                : "JSON files (*.json)|*.json|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == true)
        {
            LoadFileInto(kind.Value, dialog.FileName);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        FileKind? kind = PromptFileKind("Save");
        if (kind is null)
        {
            return;
        }

        SaveFileDialog dialog = new()
        {
            Filter = kind == FileKind.Yaml
                ? "YAML files (*.yaml;*.yml)|*.yaml;*.yml|All files (*.*)|*.*"
                : "JSON files (*.json)|*.json|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == true)
        {
            try
            {
                string text = kind == FileKind.Yaml ? YamlTextBox.Text : JsonTextBox.Text;
                File.WriteAllText(dialog.FileName, text);
                ShowStatus($"Saved {Path.GetFileName(dialog.FileName)}.", isError: false);
            }
            catch (Exception ex)
            {
                ShowStatus($"Could not save file: {ex.Message}", isError: true);
            }
        }
    }

    private void TextBox_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void YamlTextBox_Drop(object sender, DragEventArgs e) => HandleDrop(e, FileKind.Yaml);

    private void JsonTextBox_Drop(object sender, DragEventArgs e) => HandleDrop(e, FileKind.Json);

    private void HandleDrop(DragEventArgs e, FileKind kind)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
        {
            LoadFileInto(kind, files[0]);
        }
    }

    private void LoadFileInto(FileKind kind, string filePath)
    {
        try
        {
            string text = File.ReadAllText(filePath);
            if (kind == FileKind.Yaml)
            {
                YamlTextBox.Text = text;
                ShowStatus($"Loaded {Path.GetFileName(filePath)}.", isError: false);
            }
            else
            {
                if (TryPrettyPrintJson(text, out string pretty))
                {
                    JsonTextBox.Text = pretty;
                    ShowStatus($"Loaded {Path.GetFileName(filePath)}.", isError: false);
                }
                else
                {
                    JsonTextBox.Text = text;
                    ShowStatus($"Loaded {Path.GetFileName(filePath)}, but it isn't valid JSON so it couldn't be pretty-printed.", isError: true);
                }
            }
        }
        catch (Exception ex)
        {
            ShowStatus($"Could not open file: {ex.Message}", isError: true);
        }
    }

    private static bool TryPrettyPrintJson(string json, out string pretty)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            pretty = JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions { WriteIndented = true });
            return true;
        }
        catch (JsonException)
        {
            pretty = json;
            return false;
        }
    }

    private FileKind? PromptFileKind(string action)
    {
        FileKindDialog dialog = new(action) { Owner = this };
        dialog.ShowDialog();
        return dialog.SelectedKind;
    }

    private void ShowStatus(string message, bool isError)
    {
        StatusText.Text = message;
        StatusText.Foreground = isError ? Brushes.Red : Brushes.Green;
    }
}
