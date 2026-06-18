namespace KeepAwake;

internal sealed partial class MainForm
{
    private void BuildHistoryExportControls(FlowLayoutPanel panel)
    {
        var csvButton = new FlatButton { Text = T("导出历史 CSV", "Export history CSV"), AutoSize = true };
        csvButton.Click += (_, _) => ExportHistory("CSV (*.csv)|*.csv", "keep-awake-history.csv", SessionHistoryExporter.ToCsv);

        var jsonButton = new FlatButton { Text = T("导出历史 JSON", "Export history JSON"), AutoSize = true };
        jsonButton.Click += (_, _) => ExportHistory("JSON (*.json)|*.json", "keep-awake-history.json", SessionHistoryExporter.ToJson);

        panel.Controls.Add(csvButton);
        panel.Controls.Add(jsonButton);
    }

    private void ExportHistory(string filter, string fileName, Func<SessionHistory, string> exporter)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = filter,
            FileName = fileName
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var history = SessionHistoryStore.CreateDefault().Load();
        File.WriteAllText(dialog.FileName, exporter(history));
        ShowNotification("Keep Awake", T("历史已导出。", "History exported."));
    }
}
