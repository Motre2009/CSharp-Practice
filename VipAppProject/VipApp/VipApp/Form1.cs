using System;
using System.Windows.Forms;

namespace VipApp;

public partial class Form1 : Form
{
    private bool _isVip = false;

    public Form1()
    {
        InitializeComponent();
        UpdateUI();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text.Trim();

        // ?? НЕБЕЗПЕЧНА КЛІЄНТСЬКА ПЕРЕВІРКА!
        if (login == "admin" && password == "admin")
        {
            _isVip = true;
            MessageBox.Show("Вхід успішний! Ви — VIP-користувач.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            _isVip = false;
            MessageBox.Show("Невірний логін або пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        UpdateUI();
    }

    private void btnVipFeature_Click(object sender, EventArgs e)
    {
        if (_isVip)
        {
            MessageBox.Show("?? Вітаємо! Ви використовуєте VIP-функцію!", "VIP", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("? Ця функція доступна лише VIP-користувачам.", "Доступ заборонено", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }
    }

    private void UpdateUI()
    {
        btnVipFeature.Enabled = _isVip;
        lblStatus.Text = _isVip ? "Статус: VIP" : "Статус: Звичайний";
        lblStatus.ForeColor = _isVip ? System.Drawing.Color.Green : System.Drawing.Color.Red;
    }
}