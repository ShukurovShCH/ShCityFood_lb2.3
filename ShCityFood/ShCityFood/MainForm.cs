using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace ShCityFood
{
	public partial class MainForm : Form
	{
		private Timer _blinkTimer = new Timer();
		private bool _blinkState = false;
		private Order _selectedOrder;

		public MainForm()
		{
			InitializeComponent();
			SetupPanelsAndControls();

			UITheme.ApplyToForm(this);
			this.Text = "Городская еда — Очередь заказов";
			LoadRoleMascot();

			SetupBlinkAndSound();
			RefreshOrdersList();
		}

		private void SetupPanelsAndControls()
		{
			Point pos = new Point(0, 0);
			OrdersPanel.Location = pos;
			OrderPanel.Location = pos;
			ChatPanel.Location = pos;
			SetPanel.Location = pos;
			this.ClientSize = OrdersPanel.Size;

			cbOrderStatus.DropDownStyle = ComboBoxStyle.DropDownList;
			FillStatusesByRole();

			lbOrders.DoubleClick += LbOrders_DoubleClick;

			if (MainController.CurrentUser != null)
			{
				cbSound.Checked = MainController.CurrentUser.SoundEnabled;
				cbAnim.Checked = MainController.CurrentUser.AnimEnabled;
			}
			else
			{
				cbSound.Checked = true;
				cbAnim.Checked = true;
			}

			EnableWordWrap(lbOrders);
			EnableWordWrap(lbChat);

			Control tbChatInput = null;

			foreach (Control c in ChatPanel.Controls)
			{
				if (c is TextBox || c is RichTextBox)
				{
					tbChatInput = c;
					break;
				}
			}

			if (tbChatInput != null)
			{
				tbChatInput.KeyDown += TbChatInput_KeyDown;
			}

			ShowPanel(OrdersPanel);

			this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape && !OrdersPanel.Visible)
                {
                    btnBackToOrders_Click(s, e); // Возврат в очередь заказов по Esc
                }
            };
		}

		private void TbChatInput_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				btnSendChat_Click(sender, e);
			}
		}

		private void AddRuStatus(OrderStatus st)
		{
			cbOrderStatus.Items.Add(new StatusItem { Value = st, NameRu = Order.TranslateStatus(st) });
		}

		private void FillStatusesByRole()
		{
			cbOrderStatus.Items.Clear();
			var role = MainController.CurrentUser != null ? MainController.CurrentUser.Role : UserRole.Dispatcher;

			if (role == UserRole.Crafter)
			{
				AddRuStatus(OrderStatus.InCraft);
				AddRuStatus(OrderStatus.ToCourier);
			}
			else if (role == UserRole.Courier)
			{
				AddRuStatus(OrderStatus.PickedUp);
				AddRuStatus(OrderStatus.OnWay);
				AddRuStatus(OrderStatus.Delivered);
			}
			else
			{
				foreach (OrderStatus st in Enum.GetValues(typeof(OrderStatus)))
					AddRuStatus(st);
			}
		}

		private bool HasNewOrders()
		{
			var orders = MainController.GetOrdersForRole();
			foreach (var o in orders)
			{
				if (o.IsNew)
				{
					return true;
				}
			}
			return false;
		}

		private void SetupBlinkAndSound()
		{
			if (HasNewOrders() &&
				MainController.CurrentUser != null &&
				MainController.CurrentUser.CanPlaySound())
			{
				MainController.PlayOrderAlert();
			}

			_blinkTimer.Interval = 500;
			_blinkTimer.Tick += BlinkTimer_Tick;
			_blinkTimer.Start();
		}

		private void BlinkTimer_Tick(object sender, EventArgs e)
		{
			bool hasNew = HasNewOrders();
			bool animEnabled = MainController.CurrentUser == null || MainController.CurrentUser.AnimEnabled;

			if (hasNew && animEnabled)
			{
				_blinkState = !_blinkState;
				lbOrders.Invalidate();
			}
			else if (_blinkState)
			{
				_blinkState = false;
				lbOrders.Invalidate();
			}
		}

		private void ShowPanel(Panel target)
		{
			OrdersPanel.Visible = false;
			OrderPanel.Visible = false;
			ChatPanel.Visible = false;
			SetPanel.Visible = false;

			target.Visible = true;
			target.BringToFront();
		}

		private void RefreshOrdersList()
		{
			lbOrders.Items.Clear();
			foreach (var ord in MainController.GetOrdersForRole())
			{
				lbOrders.Items.Add(ord);
			}
		}

		private void LbOrders_DoubleClick(object sender, EventArgs e)
		{
			if (lbOrders.SelectedItem is Order order)
			{
				_selectedOrder = order;
				lblOrder.Text = $"Заказ #{order.Id} ({order.GetStatusRu()})";
				lblComment.Text = string.IsNullOrWhiteSpace(order.Comment) ? "Без комментария" : order.Comment;

				lbInf.Items.Clear();
				foreach (var item in order.Items)
					lbInf.Items.Add(item);

				StatusItem currentItem = null;

				foreach (object obj in cbOrderStatus.Items)
				{
					if (obj is StatusItem item && item.Value == order.Status)
					{
						currentItem = item;
						break;
					}
				}

				if (currentItem != null)
					cbOrderStatus.SelectedItem = currentItem;
				else if (cbOrderStatus.Items.Count > 0)
					cbOrderStatus.SelectedIndex = 0;

				ShowPanel(OrderPanel);
			}
		}

		private void btnTestOrder_Click(object sender, EventArgs e)
		{
			MainController.SimulateNewOrder();
			RefreshOrdersList();
		}

		private void btnReviews_Click(object sender, EventArgs e)
		{
			ListRatingForm rf = new ListRatingForm();
			rf.ShowDialog();
		}

		private void btnSettings_Click(object sender, EventArgs e)
		{
			ShowPanel(SetPanel);
		}

		private void btnChangeStatus_Click(object sender, EventArgs e)
		{
			if (_selectedOrder != null && cbOrderStatus.SelectedItem is StatusItem selectedStatus)
			{
				MainController.UpdateStatus(_selectedOrder, selectedStatus.Value);
				lblOrder.Text = $"Заказ #{_selectedOrder.Id} ({_selectedOrder.GetStatusRu()})";
				RefreshOrdersList();
				MessageBox.Show($"Статус изменён на: {_selectedOrder.GetStatusRu()}", "Городская еда");
			}
		}

		private void btnExportOrder_Click(object sender, EventArgs e)
		{
			if (_selectedOrder != null)
			{
				string path = MainController.ExportOrderToTxt(_selectedOrder);
				MessageBox.Show($"Заказ выгружен в текстовый файл:\n{path}", "Выгрузка завершена");
			}
		}

		private void btnOpenChat_Click(object sender, EventArgs e)
		{
			lbChat.Items.Clear();
			foreach (var msg in MainController.ChatMessages)
				lbChat.Items.Add(msg);

			if (lbChat.Items.Count > 0)
				lbChat.TopIndex = lbChat.Items.Count - 1;

			ShowPanel(ChatPanel);
		}

		private void btnSendChat_Click(object sender, EventArgs e)
		{
			Control tbInput = null;

			foreach (Control c in ChatPanel.Controls)
			{
				if (c is TextBox || c is RichTextBox)
				{
					tbInput = c;
					break;
				}
			}

			if (tbInput != null && !string.IsNullOrWhiteSpace(tbInput.Text))
			{
				string roleName = MainController.CurrentUser != null ? MainController.CurrentUser.GetRoleRu() : "Пользователь";
				string msg = $"Вы ({roleName}): {tbInput.Text.Trim()}";

				MainController.ChatMessages.Add(msg);
				lbChat.Items.Add(msg);
				tbInput.Text = "";

				lbChat.TopIndex = lbChat.Items.Count - 1;
			}
		}

		private void btnConfirmSettings_Click(object sender, EventArgs e)
		{
			if (MainController.CurrentUser != null)
			{
				MainController.CurrentUser.SoundEnabled = cbSound.Checked;
				MainController.CurrentUser.AnimEnabled = cbAnim.Checked;
			}
			MessageBox.Show("Настройки сохранены!", "Городская еда");
		}

		private void btnBackToOrders_Click(object sender, EventArgs e)
		{
			RefreshOrdersList();
			ShowPanel(OrdersPanel);
		}

		private void EnableWordWrap(ListBox lb)
		{
			lb.DrawMode = DrawMode.OwnerDrawVariable;
			lb.MeasureItem += ListBox_MeasureItem;
			lb.DrawItem += ListBox_DrawItem;
		}

		private void ListBox_MeasureItem(object sender, MeasureItemEventArgs e)
		{
			ListBox lb = sender as ListBox;
			if (lb == null || e.Index < 0)
			{
				return;
			}

			string text = lb.Items[e.Index].ToString();
			SizeF size = e.Graphics.MeasureString(text, lb.Font, lb.Width - 10);
			e.ItemHeight = (int)size.Height + 6;
		}

		private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
		{
			ListBox lb = sender as ListBox;
			if (lb == null || e.Index < 0)
			{
				return;
			}

			bool isNewOrder = false;
			if (lb.Items[e.Index] is Order ord)
			{
				isNewOrder = ord.IsNew;
			}

			bool animEnabled = MainController.CurrentUser == null || MainController.CurrentUser.AnimEnabled;
			bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

			Color bgColor = e.BackColor;
			if (!isSelected)
			{
				if (isNewOrder && animEnabled && _blinkState)
				{
					bgColor = UITheme.Cantaloupe;
				}
				else
				{
					bgColor = Color.White;
				}
			}

			using (Brush bgBrush = new SolidBrush(bgColor))
			{
				e.Graphics.FillRectangle(bgBrush, e.Bounds);
			}

			string text = lb.Items[e.Index].ToString();
			Color textColor;
			if (isSelected)
			{
				textColor = SystemColors.HighlightText;
			}
			else
			{
				textColor = Color.Black;
			}

			using (Brush textBrush = new SolidBrush(textColor))
			{
				e.Graphics.DrawString(text, lb.Font, textBrush, new RectangleF(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height));
			}

			e.DrawFocusRectangle();
		}

		private void LoadRoleMascot()
		{
			pbMem.SizeMode = PictureBoxSizeMode.Zoom;
			pbMem.BackColor = Color.Transparent;

			string fileName = "admin.png";
			if (MainController.CurrentUser != null)
			{
				if (MainController.CurrentUser.Role == UserRole.Crafter)
					fileName = "crafter.png";
				else if (MainController.CurrentUser.Role == UserRole.Courier)
					fileName = "courier.png";
			}

			string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
			if (System.IO.File.Exists(fullPath))
			{
				pbMem.Image = Image.FromFile(fullPath);
			}
		}

	}
}
