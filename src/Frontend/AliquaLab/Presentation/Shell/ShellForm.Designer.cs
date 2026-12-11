#nullable enable

namespace AliquaLab.Presentation.Shell;

partial class ShellForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        _menu = new MenuStrip();
        _sessionMenuItem = new ToolStripMenuItem();
        _signOutMenuItem = new ToolStripMenuItem();
        _exitMenuItem = new ToolStripMenuItem();
        _statusStrip = new StatusStrip();
        _stationStatusLabel = new ToolStripStatusLabel();
        _userStatusLabel = new ToolStripStatusLabel();
        _dateStatusLabel = new ToolStripStatusLabel();
        _serverStatusLabel = new ToolStripStatusLabel();
        _clientStatusLabel = new ToolStripStatusLabel();
        _dateTimer = new System.Windows.Forms.Timer(components);
        _menu.SuspendLayout();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // _menu
        //
        _menu.Items.AddRange(new ToolStripItem[] { _sessionMenuItem });
        _menu.Location = new Point(0, 0);
        _menu.Name = "_menu";
        _menu.Size = new Size(1000, 24);
        _menu.TabIndex = 0;
        //
        // _sessionMenuItem
        //
        _sessionMenuItem.DropDownItems.AddRange(new ToolStripItem[] { _signOutMenuItem, _exitMenuItem });
        _sessionMenuItem.Name = "_sessionMenuItem";
        _sessionMenuItem.Text = "Sesión";
        //
        // _signOutMenuItem
        //
        _signOutMenuItem.Name = "_signOutMenuItem";
        _signOutMenuItem.Text = "Cerrar sesión";
        _signOutMenuItem.Click += SignOutMenuItem_Click;
        //
        // _exitMenuItem
        //
        _exitMenuItem.Name = "_exitMenuItem";
        _exitMenuItem.Text = "Salir";
        _exitMenuItem.Click += ExitMenuItem_Click;
        //
        // _statusStrip
        //
        _statusStrip.Items.AddRange(new ToolStripItem[]
        {
            _stationStatusLabel, _userStatusLabel, _dateStatusLabel, _serverStatusLabel, _clientStatusLabel,
        });
        _statusStrip.Location = new Point(0, 578);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Size = new Size(1000, 22);
        _statusStrip.TabIndex = 1;
        //
        // _stationStatusLabel
        //
        _stationStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
        _stationStatusLabel.Name = "_stationStatusLabel";
        _stationStatusLabel.Text = "Estación:";
        //
        // _userStatusLabel
        //
        _userStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
        _userStatusLabel.Name = "_userStatusLabel";
        _userStatusLabel.Text = "Usuario:";
        //
        // _dateStatusLabel
        //
        _dateStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
        _dateStatusLabel.Name = "_dateStatusLabel";
        _dateStatusLabel.Text = "Fecha:";
        //
        // _serverStatusLabel
        //
        _serverStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
        _serverStatusLabel.Name = "_serverStatusLabel";
        _serverStatusLabel.Text = "Servidor:";
        //
        // _clientStatusLabel
        //
        _clientStatusLabel.Name = "_clientStatusLabel";
        _clientStatusLabel.Spring = true;
        _clientStatusLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // _dateTimer
        //
        _dateTimer.Interval = 30000;
        _dateTimer.Tick += DateTimer_Tick;
        //
        // ShellForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(_statusStrip);
        Controls.Add(_menu);
        Font = new Font("Segoe UI", 9F);
        MainMenuStrip = _menu;
        Name = "ShellForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AliquaLab - Menú principal";
        _menu.ResumeLayout(false);
        _menu.PerformLayout();
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip _menu = null!;
    private ToolStripMenuItem _sessionMenuItem = null!;
    private ToolStripMenuItem _signOutMenuItem = null!;
    private ToolStripMenuItem _exitMenuItem = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _stationStatusLabel = null!;
    private ToolStripStatusLabel _userStatusLabel = null!;
    private ToolStripStatusLabel _dateStatusLabel = null!;
    private ToolStripStatusLabel _serverStatusLabel = null!;
    private ToolStripStatusLabel _clientStatusLabel = null!;
    private System.Windows.Forms.Timer _dateTimer = null!;
}
