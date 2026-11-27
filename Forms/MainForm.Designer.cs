#nullable enable

namespace YMH219_KeyEventLogger.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlTop = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlStatus = null!;
    private Label lblStatusIndicator = null!;
    private Label lblStats = null!;
    private Panel pnlControls = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private Button btnClear = null!;
    private Button btnSave = null!;
    private ListBox lstLogs = null!;
    private Panel pnlTestArea = null!;
    private Label lblTestHint = null!;
    private TextBox txtTestInput = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Color Theory Palette (60-30-10 Rule):
        // 60% Primary Surface:   #12161F (18, 22, 31) & #1A202C (26, 32, 44)
        // 30% Secondary Brand:   #0D9488 (13, 148, 136) - Electric Teal
        // 10% Complementary Pop: #F43F5E (244, 63, 94)  - Warm Coral

        Color bgPrimary = Color.FromArgb(18, 22, 31);
        Color bgSurface = Color.FromArgb(26, 32, 44);
        Color bgElevated = Color.FromArgb(36, 44, 61);
        Color tealPrimary = Color.FromArgb(13, 148, 136);
        Color coralAccent = Color.FromArgb(244, 63, 94);
        Color textPrimary = Color.FromArgb(241, 245, 249);
        Color textMuted = Color.FromArgb(148, 163, 184);

        pnlTop = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlStatus = new Panel();
        lblStatusIndicator = new Label();
        lblStats = new Label();
        pnlControls = new Panel();
        btnStart = new Button();
        btnStop = new Button();
        btnClear = new Button();
        btnSave = new Button();
        pnlTestArea = new Panel();
        lblTestHint = new Label();
        txtTestInput = new TextBox();
        lstLogs = new ListBox();

        pnlTop.SuspendLayout();
        pnlStatus.SuspendLayout();
        pnlControls.SuspendLayout();
        pnlTestArea.SuspendLayout();
        SuspendLayout();

        // pnlTop (30% Teal Accent Header Bar)
        pnlTop.BackColor = tealPrimary;
        pnlTop.Controls.Add(lblSubtitle);
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(20, 14, 20, 14);
        pnlTop.Size = new Size(880, 78);

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Key Event Logger — Eğitsel Klavye Olay İzleyici";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(204, 251, 241);
        lblSubtitle.Location = new Point(22, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Güvenlik Notu: Yalnızca bu pencere aktif (odakta) iken gerçekleşen klavye olaylarını yakalar.";

        // pnlStatus (60% Elevated Slate Surface)
        pnlStatus.BackColor = bgSurface;
        pnlStatus.Controls.Add(lblStatusIndicator);
        pnlStatus.Controls.Add(lblStats);
        pnlStatus.Dock = DockStyle.Top;
        pnlStatus.Location = new Point(0, 78);
        pnlStatus.Name = "pnlStatus";
        pnlStatus.Size = new Size(880, 46);

        // lblStatusIndicator
        lblStatusIndicator.AutoSize = true;
        lblStatusIndicator.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatusIndicator.ForeColor = coralAccent;
        lblStatusIndicator.Location = new Point(20, 13);
        lblStatusIndicator.Name = "lblStatusIndicator";
        lblStatusIndicator.Text = "● DURUM: KAYIT DURDURULDU";

        // lblStats
        lblStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblStats.AutoSize = true;
        lblStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblStats.ForeColor = textMuted;
        lblStats.Location = new Point(490, 14);
        lblStats.Name = "lblStats";
        lblStats.Text = "Toplam Olay: 0  |  En Sık Tuş: Henüz kayıt yok";

        // pnlControls (60% Primary Dark Canvas)
        pnlControls.BackColor = bgPrimary;
        pnlControls.Controls.Add(btnStart);
        pnlControls.Controls.Add(btnStop);
        pnlControls.Controls.Add(btnClear);
        pnlControls.Controls.Add(btnSave);
        pnlControls.Dock = DockStyle.Top;
        pnlControls.Location = new Point(0, 124);
        pnlControls.Name = "pnlControls";
        pnlControls.Size = new Size(880, 62);

        // btnStart (30% Secondary Teal)
        btnStart.BackColor = tealPrimary;
        btnStart.Cursor = Cursors.Hand;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(20, 13);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(135, 36);
        btnStart.TabStop = false;
        btnStart.Text = "▶ Başlat";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += BtnStart_Click;

        // btnStop (10% Complementary Coral Accent)
        btnStop.BackColor = coralAccent;
        btnStop.Cursor = Cursors.Hand;
        btnStop.Enabled = false;
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(165, 13);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(135, 36);
        btnStop.TabStop = false;
        btnStop.Text = "■ Durdur";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += BtnStop_Click;

        // btnClear (Neutral Slate Surface)
        btnClear.BackColor = bgElevated;
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
        btnClear.FlatAppearance.BorderSize = 1;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClear.ForeColor = textPrimary;
        btnClear.Location = new Point(310, 13);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(135, 36);
        btnClear.TabStop = false;
        btnClear.Text = "🗑 Temizle";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += BtnClear_Click;

        // btnSave (30% Teal Outline / Subtle Fill)
        btnSave.BackColor = bgSurface;
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderColor = tealPrimary;
        btnSave.FlatAppearance.BorderSize = 1;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.FromArgb(45, 212, 191);
        btnSave.Location = new Point(455, 13);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(175, 36);
        btnSave.TabStop = false;
        btnSave.Text = "💾 .TXT Olarak Kaydet";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;

        // pnlTestArea (60% Elevated Slate Surface)
        pnlTestArea.BackColor = bgSurface;
        pnlTestArea.Controls.Add(lblTestHint);
        pnlTestArea.Controls.Add(txtTestInput);
        pnlTestArea.Dock = DockStyle.Bottom;
        pnlTestArea.Location = new Point(0, 470);
        pnlTestArea.Name = "pnlTestArea";
        pnlTestArea.Size = new Size(880, 70);

        // lblTestHint
        lblTestHint.AutoSize = true;
        lblTestHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblTestHint.ForeColor = textMuted;
        lblTestHint.Location = new Point(20, 10);
        lblTestHint.Name = "lblTestHint";
        lblTestHint.Text = "Deneme Alanı (İsteğe bağlı olarak buraya yazarak tuş olaylarını test edebilirsiniz):";

        // txtTestInput
        txtTestInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTestInput.BackColor = bgPrimary;
        txtTestInput.BorderStyle = BorderStyle.FixedSingle;
        txtTestInput.Font = new Font("Segoe UI", 10F);
        txtTestInput.ForeColor = textPrimary;
        txtTestInput.Location = new Point(20, 30);
        txtTestInput.Name = "txtTestInput";
        txtTestInput.PlaceholderText = "Başlat butonuna bastıktan sonra klavyeden herhangi bir tuşa basın...";
        txtTestInput.Size = new Size(840, 25);

        // lstLogs (60% Primary Dark Canvas with Crisp Mint-White Monospace Text)
        lstLogs.BackColor = bgPrimary;
        lstLogs.BorderStyle = BorderStyle.None;
        lstLogs.Dock = DockStyle.Fill;
        lstLogs.Font = new Font("Consolas", 10F, FontStyle.Regular);
        lstLogs.ForeColor = Color.FromArgb(204, 251, 241);
        lstLogs.HorizontalScrollbar = true;
        lstLogs.IntegralHeight = false;
        lstLogs.ItemHeight = 20;
        lstLogs.Location = new Point(0, 186);
        lstLogs.Name = "lstLogs";
        lstLogs.Size = new Size(880, 284);
        lstLogs.TabStop = false;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = bgPrimary;
        ClientSize = new Size(880, 540);
        Controls.Add(lstLogs);
        Controls.Add(pnlTestArea);
        Controls.Add(pnlControls);
        Controls.Add(pnlStatus);
        Controls.Add(pnlTop);
        KeyPreview = true;
        MinimumSize = new Size(780, 460);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 - Key Event Logger";

        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        Deactivate += MainForm_Deactivate;

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlStatus.ResumeLayout(false);
        pnlStatus.PerformLayout();
        pnlControls.ResumeLayout(false);
        pnlTestArea.ResumeLayout(false);
        pnlTestArea.PerformLayout();
        ResumeLayout(false);
    }
}