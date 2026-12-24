namespace ShCityFood
{
	partial class AuthorizationForm
	{
		/// <summary>
		/// Обязательная переменная конструктора.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Освободить все используемые ресурсы.
		/// </summary>
		/// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Код, автоматически созданный конструктором форм Windows

		/// <summary>
		/// Требуемый метод для поддержки конструктора — не изменяйте 
		/// содержимое этого метода с помощью редактора кода.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AuthorizationForm));
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblWarn = new System.Windows.Forms.Label();
			this.btnCon = new System.Windows.Forms.Button();
			this.lblPasA = new System.Windows.Forms.Label();
			this.lblAuthorization = new System.Windows.Forms.Label();
			this.rtbPass = new System.Windows.Forms.RichTextBox();
			this.rtbId = new System.Windows.Forms.RichTextBox();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.lblWarn);
			this.panel1.Controls.Add(this.btnCon);
			this.panel1.Controls.Add(this.lblPasA);
			this.panel1.Controls.Add(this.lblAuthorization);
			this.panel1.Controls.Add(this.rtbPass);
			this.panel1.Controls.Add(this.rtbId);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(316, 176);
			this.panel1.TabIndex = 0;
			// 
			// lblWarn
			// 
			this.lblWarn.AutoSize = true;
			this.lblWarn.Location = new System.Drawing.Point(13, 151);
			this.lblWarn.Name = "lblWarn";
			this.lblWarn.Size = new System.Drawing.Size(58, 13);
			this.lblWarn.TabIndex = 5;
			this.lblWarn.Text = "Внимание";
			// 
			// btnCon
			// 
			this.btnCon.Location = new System.Drawing.Point(74, 116);
			this.btnCon.Name = "btnCon";
			this.btnCon.Size = new System.Drawing.Size(210, 23);
			this.btnCon.TabIndex = 4;
			this.btnCon.Text = "Войти";
			this.btnCon.UseVisualStyleBackColor = true;
			this.btnCon.Click += new System.EventHandler(this.btnCon_Click);
			// 
			// lblPasA
			// 
			this.lblPasA.AutoSize = true;
			this.lblPasA.Location = new System.Drawing.Point(13, 79);
			this.lblPasA.Name = "lblPasA";
			this.lblPasA.Size = new System.Drawing.Size(45, 13);
			this.lblPasA.TabIndex = 3;
			this.lblPasA.Text = "Пароль";
			// 
			// lblAuthorization
			// 
			this.lblAuthorization.AutoSize = true;
			this.lblAuthorization.Location = new System.Drawing.Point(13, 27);
			this.lblAuthorization.Name = "lblAuthorization";
			this.lblAuthorization.Size = new System.Drawing.Size(55, 13);
			this.lblAuthorization.TabIndex = 2;
			this.lblAuthorization.Text = "Логин (id)";
			// 
			// rtbPass
			// 
			this.rtbPass.Location = new System.Drawing.Point(74, 76);
			this.rtbPass.Name = "rtbPass";
			this.rtbPass.Size = new System.Drawing.Size(210, 22);
			this.rtbPass.TabIndex = 1;
			this.rtbPass.Text = "";
			// 
			// rtbId
			// 
			this.rtbId.Location = new System.Drawing.Point(74, 24);
			this.rtbId.Name = "rtbId";
			this.rtbId.Size = new System.Drawing.Size(210, 23);
			this.rtbId.TabIndex = 0;
			this.rtbId.Text = "";
			// 
			// AuthorizationForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(340, 202);
			this.Controls.Add(this.panel1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "AuthorizationForm";
			this.Text = "AuthorizationForm";
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.RichTextBox rtbPass;
		private System.Windows.Forms.RichTextBox rtbId;
		private System.Windows.Forms.Button btnCon;
		private System.Windows.Forms.Label lblPasA;
		private System.Windows.Forms.Label lblAuthorization;
		private System.Windows.Forms.Label lblWarn;
	}
}

