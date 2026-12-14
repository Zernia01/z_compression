using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using ZCompression.Core.Archives;
using ZCompression.Core.Settings;

namespace ZCompression.App;

public partial class NewArchiveWindow : Window, INotifyPropertyChanged
{
    private string _suggestedStem = "";
    public NewArchiveWindow(IEnumerable<string>? initialSources = null, AppSettings? settings = null, bool separate = false)
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        DataContext = this;
        SeparateEnabled.IsChecked = separate;
        LocationBox.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        FileNameBox.Text = LocalizationManager.Instance["DefaultArchiveName"];
        _suggestedStem = StripArchiveExtension(FileNameBox.Text);
        settings ??= new AppSettings();
        SelectedLevel = settings.GetDefaultCompressionLevel();
        SelectedFormat = settings.GetDefaultArchiveFormat();
        LevelBox.SelectedItem = LevelBox.Items.Cast<ComboBoxItem>().First(item => Equals(item.Tag, SelectedLevel.ToString()));
        FormatBox.SelectedItem = FormatBox.Items.Cast<ComboBoxItem>().First(item => Equals(item.Tag, SelectedFormat.ToString()));
        Sources.CollectionChanged += (_, _) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SourceCountText)));
        if (initialSources is not null) AddSources(initialSources);
    }

    public ObservableCollection<CompressionSourceItem> Sources { get; } = [];
    public string SourceCountText => string.Format(LocalizationManager.Instance["ItemCount"], Sources.Count);
    public event PropertyChangedEventHandler? PropertyChanged;
    public IReadOnlyList<string> SelectedSources => Sources.Select(item => item.FullPath).ToArray();
    public string DestinationPath { get; private set; } = "";
    public ArchiveFormat SelectedFormat { get; private set; } = ArchiveFormat.Zip;
    public CompressionPreset SelectedLevel { get; private set; } = CompressionPreset.High;
    public long? SelectedVolumeSize { get; private set; }
    public bool CompressSeparately => SeparateEnabled.IsChecked == true;
    public string? SelectedPassword => PasswordEnabled.IsChecked == true ? PasswordBox.Password : null;

    private void OnAddFiles(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = LocalizationManager.Instance["AddCompressionFilesTitle"], Multiselect = true, CheckFileExists = true };
        if (dialog.ShowDialog(this) == true) AddSources(dialog.FileNames);
    }

    private void OnAddFolder(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = LocalizationManager.Instance["AddCompressionFolderTitle"], Multiselect = true };
        if (dialog.ShowDialog(this) == true) AddSources(dialog.FolderNames);
    }

    private void OnRemoveSelected(object sender, RoutedEventArgs e)
    {
        foreach (var item in SourceList.SelectedItems.Cast<CompressionSourceItem>().ToArray()) Sources.Remove(item);
        UpdateSuggestedName();
    }

    private void OnBrowseDestination(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = LocalizationManager.Instance["SaveArchiveLocationTitle"] };
        if (Directory.Exists(LocationBox.Text)) dialog.InitialDirectory = LocationBox.Text;
        if (dialog.ShowDialog(this) == true) LocationBox.Text = dialog.FolderName;
    }

    private void OnFormatChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FileNameBox is null || FormatBox.SelectedItem is not ComboBoxItem { Tag: string format }) return;
        var extension = format switch { "Rar" => ".rar", "SevenZip" => ".7z", "Tar" => ".tar", "TarGZip" => ".tar.gz", _ => ".zip" };
        FileNameBox.Text = StripArchiveExtension(FileNameBox.Text) + extension;
        if (RarOptionsPanel is not null) RarOptionsPanel.Visibility = format == "Rar" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnStartCompression(object sender, RoutedEventArgs e)
    {
        ValidationText.Text = "";
        if (Sources.Count == 0) { ValidationText.Text = LocalizationManager.Instance["ValidationSources"]; return; }
        if (string.IsNullOrWhiteSpace(LocationBox.Text)) { ValidationText.Text = LocalizationManager.Instance["ValidationLocation"]; return; }
        if (string.IsNullOrWhiteSpace(FileNameBox.Text)) { ValidationText.Text = LocalizationManager.Instance["ValidationName"]; return; }
        if (FileNameBox.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) { ValidationText.Text = LocalizationManager.Instance["ValidationInvalidName"]; return; }

        SelectedFormat = ParseEnumTag(FormatBox, ArchiveFormat.Zip);
        if (PasswordEnabled.IsChecked == true && (string.IsNullOrEmpty(PasswordBox.Password) || SelectedFormat is not (ArchiveFormat.Zip or ArchiveFormat.Rar)))
        {
            ValidationText.Text = LocalizationManager.Instance["PasswordCreationHint"];
            return;
        }
        if (SelectedFormat == ArchiveFormat.Rar && RarCommandLine.FindExecutable() is null)
        {
            ValidationText.Text = LocalizationManager.Instance["RarToolRequired"];
            return;
        }
        SelectedLevel = ParseEnumTag(LevelBox, CompressionPreset.High);
        SelectedVolumeSize = null;
        if (SplitEnabled.IsChecked == true)
        {
            if (!long.TryParse(SplitSizeBox.Text.Trim(), out var amount) || amount < 1 || amount > 1048576)
            { ValidationText.Text = LocalizationManager.Instance["SplitSizeInvalid"]; return; }
            SelectedVolumeSize = amount * (SplitUnitBox.SelectedIndex == 1 ? 1024L * 1024 * 1024 : 1024L * 1024);
        }
        var extension = SelectedFormat switch { ArchiveFormat.Rar => ".rar", ArchiveFormat.SevenZip => ".7z", ArchiveFormat.Tar => ".tar", ArchiveFormat.TarGZip => ".tar.gz", _ => ".zip" };
        var fileName = StripArchiveExtension(FileNameBox.Text) + extension;
        DestinationPath = Path.GetFullPath(Path.Combine(LocationBox.Text.Trim(), fileName));
        DialogResult = true;
    }

    private void AddSources(IEnumerable<string> paths)
    {
        foreach (var path in paths.Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (Sources.Any(item => string.Equals(item.FullPath, path, StringComparison.OrdinalIgnoreCase))) continue;
            var isDirectory = Directory.Exists(path);
            if (!isDirectory && !File.Exists(path)) continue;
            var size = isDirectory ? 0 : new FileInfo(path).Length;
            Sources.Add(new CompressionSourceItem(path, Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar)), isDirectory, size));
        }
        UpdateSuggestedName();
    }

    private void UpdateSuggestedName()
    {
        if (StripArchiveExtension(FileNameBox.Text) != _suggestedStem) return;
        _suggestedStem = Sources.Count switch
        {
            0 => StripArchiveExtension(LocalizationManager.Instance["DefaultArchiveName"]),
            1 => StripArchiveExtension(Sources[0].Name),
            _ => QuickArchiveService.GetCompressionName(SelectedSources),
        };
        FileNameBox.Text = _suggestedStem + CurrentExtension();
    }

    private string CurrentExtension() => FormatBox.SelectedItem is ComboBoxItem { Tag: string tag } ? tag switch { "Rar" => ".rar", "SevenZip" => ".7z", "Tar" => ".tar", "TarGZip" => ".tar.gz", _ => ".zip" } : ".zip";
    private static string StripArchiveExtension(string name)
    {
        foreach (var extension in new[] { ".tar.gz", ".zip", ".rar", ".7z", ".tar", ".tgz" })
            if (name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) return name[..^extension.Length];
        return name;
    }
    private static T ParseEnumTag<T>(ComboBox comboBox, T fallback) where T : struct =>
        comboBox.SelectedItem is ComboBoxItem { Tag: string tag } && Enum.TryParse<T>(tag, out var value) ? value : fallback;
}
