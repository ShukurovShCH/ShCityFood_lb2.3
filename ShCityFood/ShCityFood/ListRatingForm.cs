using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ShCityFood
{
	public partial class ListRatingForm : Form
	{
		private int _editingIndex = -1;

		private ListBox _lbReviews;
		private Label _lblRating;
		private ComboBox _cbTarget;
		private ComboBox _cbScore;
		private Control _tbReviewText;

		public ListRatingForm()
		{
			InitializeComponent();
			SetupRatingPanels();

			UITheme.ApplyToForm(this);
			this.Text = "Городская еда — Отзывы и рейтинг";

			RefreshReviews();
		}

		private void SetupRatingPanels()
		{
		    Point pos = new Point(0, 0);
			RatingPanel.Location = pos;
			RatOnePanel.Location = pos;
			this.ClientSize = RatingPanel.Size;

			_lbReviews = FindFirstListBox(RatingPanel.Controls);
			if (_lbReviews == null)
			{
				_lbReviews = FindFirstListBox(this.Controls);
			}

			_lblRating = FindRatingLabel(RatingPanel.Controls);
			if (_lblRating == null)
			{
				_lblRating = FindRatingLabel(this.Controls);
			}

			var combos = RatOnePanel.Controls.OfType<ComboBox>().OrderBy(c => c.Top).ToList();
			if (combos.Count == 0)
				combos = this.Controls.OfType<ComboBox>().OrderBy(c => c.Top).ToList();

			if (combos.Count >= 1)
			{
				_cbTarget = combos[0];
				_cbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
				_cbTarget.Items.Clear();
				_cbTarget.Items.AddRange(new object[] { "Заказ #104", "Заказ #105", "Заказ #106", "Работа сервиса" });
				_cbTarget.SelectedIndex = 0;
			}

			if (combos.Count >= 2)
			{
				_cbScore = combos[1];
				_cbScore.DropDownStyle = ComboBoxStyle.DropDownList;
				_cbScore.Items.Clear();
				_cbScore.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
				_cbScore.SelectedIndex = 4;
			}

			_tbReviewText = FindTextInput(RatOnePanel.Controls);
			if (_tbReviewText == null)
			{
				_tbReviewText = FindTextInput(this.Controls);
			}

			ShowRatingPanel(RatingPanel);

			this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    if (RatOnePanel.Visible) ShowRatingPanel(RatingPanel);
                    else this.Close();
                }
            };
		}

		private ListBox FindFirstListBox(Control.ControlCollection controls)
		{
			foreach (Control c in controls)
			{
				if (c is ListBox lb)
				{
					return lb;
				}
			}
			return null;
		}

		private Label FindRatingLabel(Control.ControlCollection controls)
		{
			foreach (Control c in controls)
			{
				if (c is Label lbl && lbl.Text.Contains("рейтинг"))
				{
					return lbl;
				}
			}
			return null;
		}

		private Control FindTextInput(Control.ControlCollection controls)
		{
			foreach (Control c in controls)
			{
				if (c is TextBox || c is RichTextBox)
				{
					return c;
				}
			}
			return null;
		}

		private void ShowRatingPanel(Panel target)
		{
			RatingPanel.Visible = false;
			RatOnePanel.Visible = false;

			target.Visible = true;
			target.BringToFront();
		}

		private void RefreshReviews()
		{
			if (_lbReviews != null)
			{
				_lbReviews.Items.Clear();
				foreach (var rev in MainController.Reviews)
					_lbReviews.Items.Add(rev);
			}

			if (_lblRating != null)
			{
				double avg = 5.0;
				var scores = new List<int>();
				foreach (var r in MainController.Reviews)
				{
					if (r.Contains("5/5")) scores.Add(5);
					else if (r.Contains("4/5")) scores.Add(4);
					else if (r.Contains("3/5")) scores.Add(3);
					else if (r.Contains("2/5")) scores.Add(2);
					else if (r.Contains("1/5")) scores.Add(1);
				}
				if (scores.Count > 0) avg = scores.Average();
				_lblRating.Text = $"Ваш рейтинг: {avg:F1}";
			}
		}

		private void btnAddReview_Click(object sender, EventArgs e)
		{
			_editingIndex = -1;
			if (_tbReviewText != null) _tbReviewText.Text = "";
			ShowRatingPanel(RatOnePanel);
		}

		private void btnEditReview_Click(object sender, EventArgs e)
		{
			if (_lbReviews != null && _lbReviews.SelectedIndex >= 0)
			{
				_editingIndex = _lbReviews.SelectedIndex;
				string selected = MainController.Reviews[_editingIndex];

				int colonIdx = selected.IndexOf(':');
				if (_tbReviewText != null)
				{
					if (colonIdx >= 0)
					{
						_tbReviewText.Text = selected.Substring(colonIdx + 1).Trim();
					}
					else
					{
						_tbReviewText.Text = selected;
					}
				}

				ShowRatingPanel(RatOnePanel);
			}
			else
			{
				MessageBox.Show("Выберите отзыв в списке для изменения!", "Внимание");
			}
		}

		// Кнопка "Удалить" (на первой панели)
		private void btnDeleteReview_Click(object sender, EventArgs e)
		{
			if (_lbReviews != null && _lbReviews.SelectedIndex >= 0)
			{
				if (MessageBox.Show("Удалить выбранный отзыв?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					MainController.Reviews.RemoveAt(_lbReviews.SelectedIndex);
					RefreshReviews();
				}
			}
			else
			{
				MessageBox.Show("Выберите отзыв для удаления!", "Внимание");
			}
		}

		// Кнопки "Сохранить" и "Опубликовать" (на второй панели)
		private void btnSaveReview_Click(object sender, EventArgs e)
		{
			string target = "Заказ";
			if (_cbTarget != null && _cbTarget.SelectedItem != null)
			{
				target = _cbTarget.SelectedItem.ToString();
			}

			string score = "5";
			if (_cbScore != null && _cbScore.SelectedItem != null)
			{
				score = _cbScore.SelectedItem.ToString();
			}

			string text = "";
			if (_tbReviewText != null)
			{
				text = _tbReviewText.Text.Trim();
			}

			if (string.IsNullOrWhiteSpace(text))
			{
				MessageBox.Show("Введите текст отзыва!", "Ошибка");
				return;
			}

			string formatted = $"{target} — {score}/5: {text}";

			if (_editingIndex >= 0)
				MainController.Reviews[_editingIndex] = formatted; // Сохраняем изменения
			else
				MainController.Reviews.Add(formatted);             // Публикуем новый

			RefreshReviews();
			ShowRatingPanel(RatingPanel);
		}

		private void btnBackToRating_Click(object sender, EventArgs e)
		{
			ShowRatingPanel(RatingPanel);
		}

		private void btnCloseForm_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
