using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace VipBypass
{
    public class EntryPoint
    {
        // Цей метод буде викликано після ін'єкції
        public static void Main()
        {
            try
            {
                // Знаходимо головну форму
                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType().Name == "Form1")
                    {
                        // Отримуємо поле _isVip через рефлексію
                        FieldInfo field = form.GetType().GetField("_isVip",
                            BindingFlags.NonPublic | BindingFlags.Instance);

                        if (field != null)
                        {
                            field.SetValue(form, true);
                            MessageBox.Show("✅ VIP-доступ отримано через ін'єкцію!", "Обхід успішний",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}