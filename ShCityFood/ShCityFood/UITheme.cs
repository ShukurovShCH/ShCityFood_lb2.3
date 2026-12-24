using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShCityFood
{
	public static class UITheme
	{
		// Цвета из вашей палитры
		public static readonly Color Exocarp = ColorTranslator.FromHtml("#788417");      // Тёмно-оливковый (заголовки, текст)
		public static readonly Color Unripe = ColorTranslator.FromHtml("#AAB626");       // Свежий салатовый (доп. кнопки)
		public static readonly Color MysticMelon = ColorTranslator.FromHtml("#F6F1DC");  // Кремово-дынный (основной фон окон и панелей)
		public static readonly Color Cantaloupe = ColorTranslator.FromHtml("#FDCB7B");   // Мягкий дынный (мигание нового заказа, поля)
		public static readonly Color Kumquat = ColorTranslator.FromHtml("#EEA64B");      // Тёплый оранжевый (основные кнопки)
		public static readonly Color OrangeZest = ColorTranslator.FromHtml("#D9641F");   // Насыщенный терракотовый (главные акценты, Вход/Отправить)

		public static void ApplyToForm(Form form)
		{
			form.BackColor = MysticMelon;
			form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
			StyleControlsRecursive(form.Controls);
		}

		private static void StyleControlsRecursive(Control.ControlCollection controls)
		{
			foreach (Control c in controls)
			{
				if (c is Panel pnl)
				{
					pnl.BackColor = MysticMelon;
				}
				else if (c is Label lbl)
				{
					// Не перекрашиваем красный текст ошибки lblWarn
					if (lbl.Name != "lblWarn")
					{
						lbl.ForeColor = Color.FromArgb(55, 60, 15); // Глубокий тёмно-оливковый для читаемости
					}
					// Если это крупный заголовок сверху — делаем жирным цвета Exocarp
					if (lbl.Font.Size >= 11f || lbl.Name == "lblOrder" || lbl.Name == "lblOrds")
					{
						lbl.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
						lbl.ForeColor = Exocarp;
					}
				}
				else if (c is Button btn)
				{
					btn.FlatStyle = FlatStyle.Flat;
					btn.FlatAppearance.BorderSize = 0;
					btn.Cursor = Cursors.Hand;
					btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

					// Если это кнопка настроек на главной панели — ставим шестерёнку!
					if (btn.Name == "btnSettings")
					{
						btn.Text = "⚙";
						btn.Font = new Font("Segoe UI Symbol", 12f, FontStyle.Bold);
						btn.BackColor = Unripe;
						btn.ForeColor = Color.White;
					}
					// Кнопки возврата / закрытия "x"
					else if (btn.Text.Trim().ToLower() == "x" || btn.Text.Trim().ToLower() == "х")
					{
						btn.BackColor = Color.FromArgb(225, 215, 185);
						btn.ForeColor = Color.FromArgb(80, 70, 50);
					}
					// Главные целевые кнопки ("Войти", "Отправить", "Сменить статус", "Сохранить", "Опубликовать", "Подтвердить")
					else if (btn.Name == "btnCon" || btn.Text.Contains("Войти") || btn.Text.Contains("Отправить") ||
							 btn.Text.Contains("Сменить") || btn.Text.Contains("Сохранить") ||
							 btn.Text.Contains("Опубликовать") || btn.Text.Contains("Подтвердить"))
					{
						btn.BackColor = OrangeZest;
						btn.ForeColor = Color.White;
					}
					// Второстепенные кнопки ("Отзывы", "Выгрузить", "Связаться", "+ Тест" и т.д.)
					else
					{
						btn.BackColor = Kumquat;
						btn.ForeColor = Color.White;
					}
				}
				else if (c is ListBox lb)
				{
					lb.BackColor = Color.White;
					lb.ForeColor = Color.FromArgb(45, 50, 15);
					lb.BorderStyle = BorderStyle.FixedSingle;
				}
				else if (c is TextBox || c is RichTextBox)
				{
					c.BackColor = Color.White;
					c.ForeColor = Color.FromArgb(45, 50, 15);
				}
				else if (c is ComboBox cb)
				{
					cb.BackColor = Color.White;
					cb.ForeColor = Color.FromArgb(45, 50, 15);
				}
				else if (c is CheckBox chk)
				{
					chk.ForeColor = Color.FromArgb(55, 60, 15);
					chk.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
				}

				if (c.HasChildren)
				{
					StyleControlsRecursive(c.Controls);
				}
			}
		}
	}
}