using YMH219_KeyEventLogger.Services;

namespace YMH219_KeyEventLogger.Forms;

public partial class MainForm : Form
{
    private readonly KeyLogManager _logManager;
    private readonly FileExportService _exportService;

    public MainForm()
    {
        InitializeComponent();
        _logManager = new KeyLogManager();
        _exportService = new FileExportService();
        UpdateStatusUI();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        HandleKeyEvent(e.KeyCode, "KeyDown", e.Modifiers);
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        HandleKeyEvent(e.KeyCode, "KeyUp", e.Modifiers);
    }

    private void HandleKeyEvent(Keys keyCode, string eventType, Keys modifiers)
    {
        if (!_logManager.IsRecording)
            return;

        var entry = _logManager.RecordEvent(keyCode, eventType, modifiers);
        if (entry != null)
        {
            lstLogs.Items.Add(entry.ToString());
            lstLogs.TopIndex = lstLogs.Items.Count - 1;
            UpdateStatsUI();
        }
    }

    private void MainForm_Deactivate(object? sender, EventArgs e)
    {
        if (_logManager.IsRecording)
        {
            lblStatusIndicator.Text = "● DURUM: KAYIT AKTİF (Pencere Odak Dışı - Beklemede)";
            lblStatusIndicator.ForeColor = Color.FromArgb(251, 191, 36); // Amber warning
        }
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        UpdateStatusUI();
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        _logManager.StartRecording();
        UpdateStatusUI();
        txtTestInput.Focus();
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _logManager.StopRecording();
        UpdateStatusUI();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _logManager.Clear();
        lstLogs.Items.Clear();
        txtTestInput.Clear();
        UpdateStatsUI();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_logManager.TotalKeyCount == 0)
        {
            MessageBox.Show(
                "Kaydedilecek herhangi bir tuş kaydı bulunmamaktadır.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            Title = "Tuş Kayıtlarını Dışa Aktar",
            FileName = $"KeyLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _exportService.ExportToTxt(saveDialog.FileName, _logManager.Entries);
                MessageBox.Show(
                    "Kayıtlar başarıyla .txt dosyasına aktarıldı.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dosya kaydedilirken bir hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private void UpdateStatusUI()
    {
        if (_logManager.IsRecording)
        {
            lblStatusIndicator.Text = "● DURUM: KAYIT AKTİF (Pencere Dinleniyor)";
            lblStatusIndicator.ForeColor = Color.FromArgb(45, 212, 191); // Bright Teal
            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }
        else
        {
            lblStatusIndicator.Text = "● DURUM: KAYIT DURDURULDU";
            lblStatusIndicator.ForeColor = Color.FromArgb(244, 63, 94); // Warm Coral
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }
    }

    private void UpdateStatsUI()
    {
        lblStats.Text = $"Toplam Olay: {_logManager.TotalKeyCount}  |  En Sık Tuş: {_logManager.GetMostFrequentKeySummary()}";
    }
}