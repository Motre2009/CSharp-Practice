namespace VipApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtLogin;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnVipFeature;
    private Label lblStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtLogin = new TextBox();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.btnVipFeature = new Button();
        this.lblStatus = new Label();

        this.SuspendLayout();

        // Login
        this.txtLogin.Location = new System.Drawing.Point(12, 12);
        this.txtLogin.PlaceholderText = "Логін";

        // Password
        this.txtPassword.Location = new System.Drawing.Point(12, 38);
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.PlaceholderText = "Пароль";

        // Login Button
        this.btnLogin.Location = new System.Drawing.Point(12, 64);
        this.btnLogin.Text = "Увійти";
        this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

        // VIP Button
        this.btnVipFeature.Location = new System.Drawing.Point(12, 100);
        this.btnVipFeature.Text = "VIP-функція";
        this.btnVipFeature.Click += new EventHandler(this.btnVipFeature_Click);

        // Status
        this.lblStatus.Location = new System.Drawing.Point(12, 130);
        this.lblStatus.Size = new System.Drawing.Size(200, 20);

        // Form
        this.ClientSize = new System.Drawing.Size(250, 160);
        this.Controls.Add(this.txtLogin);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.btnVipFeature);
        this.Controls.Add(this.lblStatus);
        this.Text = "VIP Демо (Небезпечно!)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}