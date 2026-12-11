#nullable enable

namespace AliquaLab.Presentation.Shell;

partial class LoginForm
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
        _clientLabel = new Label();
        _stationLabel = new Label();
        _userLabel = new Label();
        _userTextBox = new TextBox();
        _passwordLabel = new Label();
        _passwordTextBox = new TextBox();
        _messageLabel = new Label();
        _signInButton = new Button();
        _exitButton = new Button();
        SuspendLayout();
        //
        // _clientLabel
        //
        _clientLabel.AutoEllipsis = true;
        _clientLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _clientLabel.Location = new Point(24, 16);
        _clientLabel.Name = "_clientLabel";
        _clientLabel.Size = new Size(332, 24);
        _clientLabel.TabIndex = 0;
        _clientLabel.UseMnemonic = false;
        //
        // _stationLabel
        //
        _stationLabel.Location = new Point(24, 44);
        _stationLabel.Name = "_stationLabel";
        _stationLabel.Size = new Size(332, 20);
        _stationLabel.TabIndex = 1;
        _stationLabel.Text = "Estación:";
        //
        // _userLabel
        //
        _userLabel.AutoSize = true;
        _userLabel.Location = new Point(24, 80);
        _userLabel.Name = "_userLabel";
        _userLabel.TabIndex = 2;
        _userLabel.Text = "&Usuario:";
        //
        // _userTextBox
        //
        _userTextBox.AccessibleName = "Usuario";
        _userTextBox.Enabled = false;
        _userTextBox.Location = new Point(104, 77);
        _userTextBox.MaxLength = 50;
        _userTextBox.Name = "_userTextBox";
        _userTextBox.Size = new Size(252, 23);
        _userTextBox.TabIndex = 3;
        //
        // _passwordLabel
        //
        _passwordLabel.AutoSize = true;
        _passwordLabel.Location = new Point(24, 114);
        _passwordLabel.Name = "_passwordLabel";
        _passwordLabel.TabIndex = 4;
        _passwordLabel.Text = "C&lave:";
        //
        // _passwordTextBox
        //
        _passwordTextBox.AccessibleName = "Clave";
        _passwordTextBox.Enabled = false;
        _passwordTextBox.Location = new Point(104, 111);
        _passwordTextBox.MaxLength = 10;
        _passwordTextBox.Name = "_passwordTextBox";
        _passwordTextBox.Size = new Size(252, 23);
        _passwordTextBox.TabIndex = 5;
        _passwordTextBox.UseSystemPasswordChar = true;
        //
        // _messageLabel
        //
        _messageLabel.Location = new Point(24, 146);
        _messageLabel.Name = "_messageLabel";
        _messageLabel.Size = new Size(332, 72);
        _messageLabel.TabIndex = 6;
        _messageLabel.UseMnemonic = false;
        //
        // _signInButton
        //
        _signInButton.Enabled = false;
        _signInButton.Location = new Point(170, 228);
        _signInButton.Name = "_signInButton";
        _signInButton.Size = new Size(90, 30);
        _signInButton.TabIndex = 7;
        _signInButton.Text = "&Ingresar";
        _signInButton.Click += SignInButton_Click;
        //
        // _exitButton
        //
        _exitButton.Location = new Point(266, 228);
        _exitButton.Name = "_exitButton";
        _exitButton.Size = new Size(90, 30);
        _exitButton.TabIndex = 8;
        _exitButton.Text = "&Salir";
        _exitButton.Click += ExitButton_Click;
        //
        // LoginForm
        //
        AcceptButton = _signInButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _exitButton;
        ClientSize = new Size(380, 276);
        Controls.Add(_clientLabel);
        Controls.Add(_stationLabel);
        Controls.Add(_userLabel);
        Controls.Add(_userTextBox);
        Controls.Add(_passwordLabel);
        Controls.Add(_passwordTextBox);
        Controls.Add(_messageLabel);
        Controls.Add(_signInButton);
        Controls.Add(_exitButton);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AliquaLab - Inicio de sesión";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label _clientLabel = null!;
    private Label _stationLabel = null!;
    private Label _userLabel = null!;
    private TextBox _userTextBox = null!;
    private Label _passwordLabel = null!;
    private TextBox _passwordTextBox = null!;
    private Label _messageLabel = null!;
    private Button _signInButton = null!;
    private Button _exitButton = null!;
}
