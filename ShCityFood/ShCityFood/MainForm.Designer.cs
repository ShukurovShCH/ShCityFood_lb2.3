namespace ShCityFood
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.lbOrders = new System.Windows.Forms.ListBox();
			this.OrdersPanel = new System.Windows.Forms.Panel();
			this.btnTestOrder = new System.Windows.Forms.Button();
			this.lblOrds = new System.Windows.Forms.Label();
			this.btnRat = new System.Windows.Forms.Button();
			this.btnSettings = new System.Windows.Forms.Button();
			this.OrderPanel = new System.Windows.Forms.Panel();
			this.btnExportOrder = new System.Windows.Forms.Button();
			this.btnChangeStatus = new System.Windows.Forms.Button();
			this.cbOrderStatus = new System.Windows.Forms.ComboBox();
			this.lblComment = new System.Windows.Forms.Label();
			this.lblCom = new System.Windows.Forms.Label();
			this.lblOrder = new System.Windows.Forms.Label();
			this.btnChatO = new System.Windows.Forms.Button();
			this.btnExitO = new System.Windows.Forms.Button();
			this.lbInf = new System.Windows.Forms.ListBox();
			this.ChatPanel = new System.Windows.Forms.Panel();
			this.rtbChat = new System.Windows.Forms.RichTextBox();
			this.lblChat = new System.Windows.Forms.Label();
			this.btnSend = new System.Windows.Forms.Button();
			this.btnExitChat = new System.Windows.Forms.Button();
			this.lbChat = new System.Windows.Forms.ListBox();
			this.SetPanel = new System.Windows.Forms.Panel();
			this.btnConSet = new System.Windows.Forms.Button();
			this.cbAnim = new System.Windows.Forms.CheckBox();
			this.cbSound = new System.Windows.Forms.CheckBox();
			this.lblSet = new System.Windows.Forms.Label();
			this.btnChatS = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.pbMem = new System.Windows.Forms.PictureBox();
			this.OrdersPanel.SuspendLayout();
			this.OrderPanel.SuspendLayout();
			this.ChatPanel.SuspendLayout();
			this.SetPanel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pbMem)).BeginInit();
			this.SuspendLayout();
			// 
			// lbOrders
			// 
			this.lbOrders.FormattingEnabled = true;
			this.lbOrders.Location = new System.Drawing.Point(20, 48);
			this.lbOrders.Name = "lbOrders";
			this.lbOrders.Size = new System.Drawing.Size(243, 251);
			this.lbOrders.TabIndex = 0;
			// 
			// OrdersPanel
			// 
			this.OrdersPanel.Controls.Add(this.pbMem);
			this.OrdersPanel.Controls.Add(this.btnTestOrder);
			this.OrdersPanel.Controls.Add(this.lblOrds);
			this.OrdersPanel.Controls.Add(this.btnRat);
			this.OrdersPanel.Controls.Add(this.btnSettings);
			this.OrdersPanel.Controls.Add(this.lbOrders);
			this.OrdersPanel.Location = new System.Drawing.Point(12, 12);
			this.OrdersPanel.Name = "OrdersPanel";
			this.OrdersPanel.Size = new System.Drawing.Size(283, 426);
			this.OrdersPanel.TabIndex = 1;
			// 
			// btnTestOrder
			// 
			this.btnTestOrder.BackColor = System.Drawing.SystemColors.ControlLight;
			this.btnTestOrder.Location = new System.Drawing.Point(107, 14);
			this.btnTestOrder.Name = "btnTestOrder";
			this.btnTestOrder.Size = new System.Drawing.Size(34, 28);
			this.btnTestOrder.TabIndex = 4;
			this.btnTestOrder.Text = "test";
			this.btnTestOrder.UseVisualStyleBackColor = false;
			this.btnTestOrder.Click += new System.EventHandler(this.btnTestOrder_Click);
			// 
			// lblOrds
			// 
			this.lblOrds.AutoSize = true;
			this.lblOrds.Location = new System.Drawing.Point(20, 29);
			this.lblOrds.Name = "lblOrds";
			this.lblOrds.Size = new System.Drawing.Size(67, 13);
			this.lblOrds.TabIndex = 3;
			this.lblOrds.Text = "Все заказы";
			// 
			// btnRat
			// 
			this.btnRat.Location = new System.Drawing.Point(147, 14);
			this.btnRat.Name = "btnRat";
			this.btnRat.Size = new System.Drawing.Size(83, 28);
			this.btnRat.TabIndex = 2;
			this.btnRat.Text = "Отзывы";
			this.btnRat.UseVisualStyleBackColor = true;
			this.btnRat.Click += new System.EventHandler(this.btnReviews_Click);
			// 
			// btnSettings
			// 
			this.btnSettings.Location = new System.Drawing.Point(236, 14);
			this.btnSettings.Name = "btnSettings";
			this.btnSettings.Size = new System.Drawing.Size(27, 28);
			this.btnSettings.TabIndex = 1;
			this.btnSettings.Text = "x";
			this.btnSettings.UseVisualStyleBackColor = true;
			this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
			// 
			// OrderPanel
			// 
			this.OrderPanel.Controls.Add(this.btnExportOrder);
			this.OrderPanel.Controls.Add(this.btnChangeStatus);
			this.OrderPanel.Controls.Add(this.cbOrderStatus);
			this.OrderPanel.Controls.Add(this.lblComment);
			this.OrderPanel.Controls.Add(this.lblCom);
			this.OrderPanel.Controls.Add(this.lblOrder);
			this.OrderPanel.Controls.Add(this.btnChatO);
			this.OrderPanel.Controls.Add(this.btnExitO);
			this.OrderPanel.Controls.Add(this.lbInf);
			this.OrderPanel.Location = new System.Drawing.Point(324, 12);
			this.OrderPanel.Name = "OrderPanel";
			this.OrderPanel.Size = new System.Drawing.Size(283, 426);
			this.OrderPanel.TabIndex = 4;
			// 
			// btnExportOrder
			// 
			this.btnExportOrder.Location = new System.Drawing.Point(157, 375);
			this.btnExportOrder.Name = "btnExportOrder";
			this.btnExportOrder.Size = new System.Drawing.Size(106, 28);
			this.btnExportOrder.TabIndex = 9;
			this.btnExportOrder.Text = "Выгрузить заказ";
			this.btnExportOrder.UseVisualStyleBackColor = true;
			this.btnExportOrder.Click += new System.EventHandler(this.btnExportOrder_Click);
			// 
			// btnChangeStatus
			// 
			this.btnChangeStatus.Location = new System.Drawing.Point(166, 336);
			this.btnChangeStatus.Name = "btnChangeStatus";
			this.btnChangeStatus.Size = new System.Drawing.Size(97, 23);
			this.btnChangeStatus.TabIndex = 8;
			this.btnChangeStatus.Text = "Сменить статус";
			this.btnChangeStatus.UseVisualStyleBackColor = true;
			this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
			// 
			// cbOrderStatus
			// 
			this.cbOrderStatus.FormattingEnabled = true;
			this.cbOrderStatus.Location = new System.Drawing.Point(23, 338);
			this.cbOrderStatus.Name = "cbOrderStatus";
			this.cbOrderStatus.Size = new System.Drawing.Size(121, 21);
			this.cbOrderStatus.TabIndex = 7;
			// 
			// lblComment
			// 
			this.lblComment.Location = new System.Drawing.Point(20, 279);
			this.lblComment.Name = "lblComment";
			this.lblComment.Size = new System.Drawing.Size(243, 46);
			this.lblComment.TabIndex = 6;
			this.lblComment.Text = "label1";
			// 
			// lblCom
			// 
			this.lblCom.AutoSize = true;
			this.lblCom.Location = new System.Drawing.Point(20, 264);
			this.lblCom.Name = "lblCom";
			this.lblCom.Size = new System.Drawing.Size(77, 13);
			this.lblCom.TabIndex = 5;
			this.lblCom.Text = "Комментарий";
			// 
			// lblOrder
			// 
			this.lblOrder.AutoSize = true;
			this.lblOrder.Location = new System.Drawing.Point(20, 29);
			this.lblOrder.Name = "lblOrder";
			this.lblOrder.Size = new System.Drawing.Size(52, 13);
			this.lblOrder.TabIndex = 3;
			this.lblOrder.Text = "Заказ №";
			// 
			// btnChatO
			// 
			this.btnChatO.Location = new System.Drawing.Point(23, 375);
			this.btnChatO.Name = "btnChatO";
			this.btnChatO.Size = new System.Drawing.Size(83, 28);
			this.btnChatO.TabIndex = 2;
			this.btnChatO.Text = "Связаться";
			this.btnChatO.UseVisualStyleBackColor = true;
			this.btnChatO.Click += new System.EventHandler(this.btnOpenChat_Click);
			// 
			// btnExitO
			// 
			this.btnExitO.Location = new System.Drawing.Point(236, 14);
			this.btnExitO.Name = "btnExitO";
			this.btnExitO.Size = new System.Drawing.Size(27, 28);
			this.btnExitO.TabIndex = 1;
			this.btnExitO.Text = "x";
			this.btnExitO.UseVisualStyleBackColor = true;
			this.btnExitO.Click += new System.EventHandler(this.btnBackToOrders_Click);
			// 
			// lbInf
			// 
			this.lbInf.FormattingEnabled = true;
			this.lbInf.Location = new System.Drawing.Point(20, 48);
			this.lbInf.Name = "lbInf";
			this.lbInf.Size = new System.Drawing.Size(243, 199);
			this.lbInf.TabIndex = 0;
			// 
			// ChatPanel
			// 
			this.ChatPanel.Controls.Add(this.rtbChat);
			this.ChatPanel.Controls.Add(this.lblChat);
			this.ChatPanel.Controls.Add(this.btnSend);
			this.ChatPanel.Controls.Add(this.btnExitChat);
			this.ChatPanel.Controls.Add(this.lbChat);
			this.ChatPanel.Location = new System.Drawing.Point(636, 12);
			this.ChatPanel.Name = "ChatPanel";
			this.ChatPanel.Size = new System.Drawing.Size(283, 426);
			this.ChatPanel.TabIndex = 6;
			// 
			// rtbChat
			// 
			this.rtbChat.Location = new System.Drawing.Point(20, 338);
			this.rtbChat.Name = "rtbChat";
			this.rtbChat.Size = new System.Drawing.Size(243, 31);
			this.rtbChat.TabIndex = 4;
			this.rtbChat.Text = "";
			// 
			// lblChat
			// 
			this.lblChat.AutoSize = true;
			this.lblChat.Location = new System.Drawing.Point(110, 14);
			this.lblChat.Name = "lblChat";
			this.lblChat.Size = new System.Drawing.Size(68, 13);
			this.lblChat.TabIndex = 3;
			this.lblChat.Text = "Собеседник";
			// 
			// btnSend
			// 
			this.btnSend.Location = new System.Drawing.Point(20, 375);
			this.btnSend.Name = "btnSend";
			this.btnSend.Size = new System.Drawing.Size(83, 28);
			this.btnSend.TabIndex = 2;
			this.btnSend.Text = "Отправить";
			this.btnSend.UseVisualStyleBackColor = true;
			this.btnSend.Click += new System.EventHandler(this.btnSendChat_Click);
			// 
			// btnExitChat
			// 
			this.btnExitChat.Location = new System.Drawing.Point(236, 6);
			this.btnExitChat.Name = "btnExitChat";
			this.btnExitChat.Size = new System.Drawing.Size(27, 28);
			this.btnExitChat.TabIndex = 1;
			this.btnExitChat.Text = "x";
			this.btnExitChat.UseVisualStyleBackColor = true;
			this.btnExitChat.Click += new System.EventHandler(this.btnBackToOrders_Click);
			// 
			// lbChat
			// 
			this.lbChat.FormattingEnabled = true;
			this.lbChat.Location = new System.Drawing.Point(20, 35);
			this.lbChat.Name = "lbChat";
			this.lbChat.Size = new System.Drawing.Size(243, 290);
			this.lbChat.TabIndex = 0;
			// 
			// SetPanel
			// 
			this.SetPanel.Controls.Add(this.btnConSet);
			this.SetPanel.Controls.Add(this.cbAnim);
			this.SetPanel.Controls.Add(this.cbSound);
			this.SetPanel.Controls.Add(this.lblSet);
			this.SetPanel.Controls.Add(this.btnChatS);
			this.SetPanel.Controls.Add(this.button2);
			this.SetPanel.Location = new System.Drawing.Point(945, 12);
			this.SetPanel.Name = "SetPanel";
			this.SetPanel.Size = new System.Drawing.Size(283, 426);
			this.SetPanel.TabIndex = 7;
			// 
			// btnConSet
			// 
			this.btnConSet.Location = new System.Drawing.Point(85, 283);
			this.btnConSet.Name = "btnConSet";
			this.btnConSet.Size = new System.Drawing.Size(134, 24);
			this.btnConSet.TabIndex = 6;
			this.btnConSet.Text = "Сохранить настройки";
			this.btnConSet.UseVisualStyleBackColor = true;
			this.btnConSet.Click += new System.EventHandler(this.btnConfirmSettings_Click);
			// 
			// cbAnim
			// 
			this.cbAnim.AutoSize = true;
			this.cbAnim.Location = new System.Drawing.Point(113, 206);
			this.cbAnim.Name = "cbAnim";
			this.cbAnim.Size = new System.Drawing.Size(77, 17);
			this.cbAnim.TabIndex = 5;
			this.cbAnim.Text = "Анимации";
			this.cbAnim.UseVisualStyleBackColor = true;
			// 
			// cbSound
			// 
			this.cbSound.AutoSize = true;
			this.cbSound.Location = new System.Drawing.Point(113, 116);
			this.cbSound.Name = "cbSound";
			this.cbSound.Size = new System.Drawing.Size(50, 17);
			this.cbSound.TabIndex = 4;
			this.cbSound.Text = "Звук";
			this.cbSound.UseVisualStyleBackColor = true;
			// 
			// lblSet
			// 
			this.lblSet.AutoSize = true;
			this.lblSet.Location = new System.Drawing.Point(110, 35);
			this.lblSet.Name = "lblSet";
			this.lblSet.Size = new System.Drawing.Size(62, 13);
			this.lblSet.TabIndex = 3;
			this.lblSet.Text = "Настройки";
			// 
			// btnChatS
			// 
			this.btnChatS.Location = new System.Drawing.Point(20, 361);
			this.btnChatS.Name = "btnChatS";
			this.btnChatS.Size = new System.Drawing.Size(243, 42);
			this.btnChatS.TabIndex = 2;
			this.btnChatS.Text = "Поддержка";
			this.btnChatS.UseVisualStyleBackColor = true;
			this.btnChatS.Click += new System.EventHandler(this.btnOpenChat_Click);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(236, 6);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(27, 28);
			this.button2.TabIndex = 1;
			this.button2.Text = "x";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.btnBackToOrders_Click);
			// 
			// pbMem
			// 
			this.pbMem.Location = new System.Drawing.Point(20, 309);
			this.pbMem.Name = "pbMem";
			this.pbMem.Size = new System.Drawing.Size(243, 94);
			this.pbMem.TabIndex = 5;
			this.pbMem.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1244, 450);
			this.Controls.Add(this.SetPanel);
			this.Controls.Add(this.ChatPanel);
			this.Controls.Add(this.OrderPanel);
			this.Controls.Add(this.OrdersPanel);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MainForm";
			this.OrdersPanel.ResumeLayout(false);
			this.OrdersPanel.PerformLayout();
			this.OrderPanel.ResumeLayout(false);
			this.OrderPanel.PerformLayout();
			this.ChatPanel.ResumeLayout(false);
			this.ChatPanel.PerformLayout();
			this.SetPanel.ResumeLayout(false);
			this.SetPanel.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pbMem)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.ListBox lbOrders;
		private System.Windows.Forms.Panel OrdersPanel;
		private System.Windows.Forms.Label lblOrds;
		private System.Windows.Forms.Button btnRat;
		private System.Windows.Forms.Button btnSettings;
		private System.Windows.Forms.Panel OrderPanel;
		private System.Windows.Forms.Label lblOrder;
		private System.Windows.Forms.Button btnChatO;
		private System.Windows.Forms.Button btnExitO;
		private System.Windows.Forms.ListBox lbInf;
		private System.Windows.Forms.Label lblCom;
		private System.Windows.Forms.Panel ChatPanel;
		private System.Windows.Forms.Label lblChat;
		private System.Windows.Forms.Button btnSend;
		private System.Windows.Forms.Button btnExitChat;
		private System.Windows.Forms.ListBox lbChat;
		private System.Windows.Forms.RichTextBox rtbChat;
		private System.Windows.Forms.Panel SetPanel;
		private System.Windows.Forms.Label lblSet;
		private System.Windows.Forms.Button btnChatS;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.CheckBox cbAnim;
		private System.Windows.Forms.CheckBox cbSound;
		private System.Windows.Forms.Button btnTestOrder;
		private System.Windows.Forms.Button btnConSet;
		private System.Windows.Forms.Label lblComment;
		private System.Windows.Forms.ComboBox cbOrderStatus;
		private System.Windows.Forms.Button btnExportOrder;
		private System.Windows.Forms.Button btnChangeStatus;
		private System.Windows.Forms.PictureBox pbMem;
	}
}