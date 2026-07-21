using System.Windows;

namespace YAMLJson;

/// <summary>
/// Interaction logic for FileKindDialog.xaml
/// </summary>
public partial class FileKindDialog : Window
{
    public FileKind? SelectedKind { get; private set; }

    public FileKindDialog(string action)
    {
        InitializeComponent();
        Title = $"{action} file";
        MessageText.Text = $"{action} as YAML or JSON?";
    }

    private void YamlButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedKind = FileKind.Yaml;
        DialogResult = true;
    }

    private void JsonButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedKind = FileKind.Json;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedKind = null;
        DialogResult = false;
    }
}
