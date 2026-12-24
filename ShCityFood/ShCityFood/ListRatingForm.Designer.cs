namespace ShCityFood
{
	partial class ListRatingForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListRatingForm));
			this.RatingPanel = new System.Windows.Forms.Panel();
			this.btnNewRaw = new System.Windows.Forms.Button();
			this.btn = new System.Windows.Forms.Button();
			this.lblRat = new System.Windows.Forms.Label();
			this.btnChatO = new System.Windows.Forms.Button();
			this.lbRat = new System.Windows.Forms.ListBox();
			this.RatOnePanel = new System.Windows.Forms.Panel();
			this.cbBallRat = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.cbRoleRat = new System.Windows.Forms.ComboBox();
			this.rtbTextRat = new System.Windows.Forms.RichTextBox();
			this.btnSaveR = new System.Windows.Forms.Button();
			this.lblR = new System.Windows.Forms.Label();
			this.btnSendR = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.btnExitO = new System.Windows.Forms.Button();
			this.RatingPanel.SuspendLayout();
			this.RatOnePanel.SuspendLayout();
			this.SuspendLayout();
			// 
			// RatingPanel
			// 
			this.RatingPanel.Controls.Add(this.btnNewRaw);
			this.RatingPanel.Controls.Add(this.btn);
			this.RatingPanel.Controls.Add(this.lblRat);
			this.RatingPanel.Controls.Add(this.btnChatO);
			this.RatingPanel.Controls.Add(this.btnExitO);
			this.RatingPanel.Controls.Add(this.lbRat);
			this.RatingPanel.Location = new System.Drawing.Point(12, 12);
			this.RatingPanel.Name = "RatingPanel";
			this.RatingPanel.Size = new System.Drawing.Size(283, 426);
			this.RatingPanel.TabIndex = 5;
			// 
			// btnNewRaw
			// 
			this.btnNewRaw.Location = new System.Drawing.Point(23, 361);
			this.btnNewRaw.Name = "btnNewRaw";
			this.btnNewRaw.Size = new System.Drawing.Size(159, 39);
			this.btnNewRaw.TabIndex = 6;
			this.btnNewRaw.Text = "Оставить отзыв";
			this.btnNewRaw.UseVisualStyleBackColor = true;
			this.btnNewRaw.Click += new System.EventHandler(this.btnAddReview_Click);
			// 
			// btn
			// 
			this.btn.Location = new System.Drawing.Point(23, 327);
			this.btn.Name = "btn";
			this.btn.Size = new System.Drawing.Size(83, 28);
			this.btn.TabIndex = 4;
			this.btn.Text = "Изменить";
			this.btn.UseVisualStyleBackColor = true;
			this.btn.Click += new System.EventHandler(this.btnEditReview_Click);
			// 
			// lblRat
			// 
			this.lblRat.AutoSize = true;
			this.lblRat.Location = new System.Drawing.Point(20, 29);
			this.lblRat.Name = "lblRat";
			this.lblRat.Size = new System.Drawing.Size(74, 13);
			this.lblRat.TabIndex = 3;
			this.lblRat.Text = "Ваш рейтинг:";
			// 
			// btnChatO
			// 
			this.btnChatO.Location = new System.Drawing.Point(180, 327);
			this.btnChatO.Name = "btnChatO";
			this.btnChatO.Size = new System.Drawing.Size(83, 28);
			this.btnChatO.TabIndex = 2;
			this.btnChatO.Text = "Удалить";
			this.btnChatO.UseVisualStyleBackColor = true;
			this.btnChatO.Click += new System.EventHandler(this.btnDeleteReview_Click);
			// 
			// lbRat
			// 
			this.lbRat.FormattingEnabled = true;
			this.lbRat.Location = new System.Drawing.Point(20, 48);
			this.lbRat.Name = "lbRat";
			this.lbRat.Size = new System.Drawing.Size(243, 264);
			this.lbRat.TabIndex = 0;
			// 
			// RatOnePanel
			// 
			this.RatOnePanel.Controls.Add(this.cbBallRat);
			this.RatOnePanel.Controls.Add(this.label1);
			this.RatOnePanel.Controls.Add(this.cbRoleRat);
			this.RatOnePanel.Controls.Add(this.rtbTextRat);
			this.RatOnePanel.Controls.Add(this.btnSaveR);
			this.RatOnePanel.Controls.Add(this.lblR);
			this.RatOnePanel.Controls.Add(this.btnSendR);
			this.RatOnePanel.Controls.Add(this.button4);
			this.RatOnePanel.Location = new System.Drawing.Point(318, 12);
			this.RatOnePanel.Name = "RatOnePanel";
			this.RatOnePanel.Size = new System.Drawing.Size(283, 426);
			this.RatOnePanel.TabIndex = 7;
			// 
			// cbBallRat
			// 
			this.cbBallRat.FormattingEnabled = true;
			this.cbBallRat.Location = new System.Drawing.Point(84, 48);
			this.cbBallRat.Name = "cbBallRat";
			this.cbBallRat.Size = new System.Drawing.Size(121, 21);
			this.cbBallRat.TabIndex = 9;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(20, 51);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(48, 13);
			this.label1.TabIndex = 8;
			this.label1.Text = "Оценка:";
			// 
			// cbRoleRat
			// 
			this.cbRoleRat.FormattingEnabled = true;
			this.cbRoleRat.Location = new System.Drawing.Point(84, 21);
			this.cbRoleRat.Name = "cbRoleRat";
			this.cbRoleRat.Size = new System.Drawing.Size(121, 21);
			this.cbRoleRat.TabIndex = 7;
			// 
			// rtbTextRat
			// 
			this.rtbTextRat.Location = new System.Drawing.Point(23, 87);
			this.rtbTextRat.Name = "rtbTextRat";
			this.rtbTextRat.Size = new System.Drawing.Size(240, 253);
			this.rtbTextRat.TabIndex = 6;
			this.rtbTextRat.Text = "";
			// 
			// btnSaveR
			// 
			this.btnSaveR.Location = new System.Drawing.Point(23, 355);
			this.btnSaveR.Name = "btnSaveR";
			this.btnSaveR.Size = new System.Drawing.Size(83, 28);
			this.btnSaveR.TabIndex = 4;
			this.btnSaveR.Text = "Сохранить";
			this.btnSaveR.UseVisualStyleBackColor = true;
			this.btnSaveR.Click += new System.EventHandler(this.btnSaveReview_Click);
			// 
			// lblR
			// 
			this.lblR.AutoSize = true;
			this.lblR.Location = new System.Drawing.Point(20, 24);
			this.lblR.Name = "lblR";
			this.lblR.Size = new System.Drawing.Size(58, 13);
			this.lblR.TabIndex = 3;
			this.lblR.Text = "Отзыв на:";
			// 
			// btnSendR
			// 
			this.btnSendR.Location = new System.Drawing.Point(171, 355);
			this.btnSendR.Name = "btnSendR";
			this.btnSendR.Size = new System.Drawing.Size(92, 28);
			this.btnSendR.TabIndex = 2;
			this.btnSendR.Text = "Опубликовать";
			this.btnSendR.UseVisualStyleBackColor = true;
			this.btnSendR.Click += new System.EventHandler(this.btnSaveReview_Click);
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(236, 14);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(27, 28);
			this.button4.TabIndex = 1;
			this.button4.Text = "x";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.btnBackToRating_Click);
			// 
			// btnExitO
			// 
			this.btnExitO.Location = new System.Drawing.Point(236, 14);
			this.btnExitO.Name = "btnExitO";
			this.btnExitO.Size = new System.Drawing.Size(27, 28);
			this.btnExitO.TabIndex = 1;
			this.btnExitO.Text = "x";
			this.btnExitO.UseVisualStyleBackColor = true;
			this.btnExitO.Click += new System.EventHandler(this.btnCloseForm_Click);
			// 
			// ListRatingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(631, 450);
			this.Controls.Add(this.RatOnePanel);
			this.Controls.Add(this.RatingPanel);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "ListRatingForm";
			this.Text = "ListRatingForm";
			this.RatingPanel.ResumeLayout(false);
			this.RatingPanel.PerformLayout();
			this.RatOnePanel.ResumeLayout(false);
			this.RatOnePanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel RatingPanel;
		private System.Windows.Forms.Label lblRat;
		private System.Windows.Forms.Button btnChatO;
		private System.Windows.Forms.ListBox lbRat;
		private System.Windows.Forms.Button btn;
		private System.Windows.Forms.Button btnNewRaw;
		private System.Windows.Forms.Panel RatOnePanel;
		private System.Windows.Forms.ComboBox cbRoleRat;
		private System.Windows.Forms.RichTextBox rtbTextRat;
		private System.Windows.Forms.Button btnSaveR;
		private System.Windows.Forms.Label lblR;
		private System.Windows.Forms.Button btnSendR;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.ComboBox cbBallRat;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnExitO;
	}
}