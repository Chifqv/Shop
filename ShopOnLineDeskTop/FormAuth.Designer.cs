namespace ShopOnLineDeskTop
{
	partial class FormAuth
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
			this.label1 = new System.Windows.Forms.Label();
			this.textBoxEmail = new System.Windows.Forms.TextBox();
			this.textBoxPasword = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.buttonEnter = new System.Windows.Forms.Button();
			this.buttonRegisret = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.label1.Location = new System.Drawing.Point(45, 51);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(41, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Email";
			// 
			// textBoxEmail
			// 
			this.textBoxEmail.Location = new System.Drawing.Point(139, 51);
			this.textBoxEmail.Name = "textBoxEmail";
			this.textBoxEmail.Size = new System.Drawing.Size(190, 20);
			this.textBoxEmail.TabIndex = 1;
			// 
			// textBoxPasword
			// 
			this.textBoxPasword.Location = new System.Drawing.Point(139, 101);
			this.textBoxPasword.Name = "textBoxPasword";
			this.textBoxPasword.Size = new System.Drawing.Size(190, 20);
			this.textBoxPasword.TabIndex = 2;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.label2.Location = new System.Drawing.Point(45, 108);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 16);
			this.label2.TabIndex = 3;
			this.label2.Text = "Пароль";
			// 
			// buttonEnter
			// 
			this.buttonEnter.Location = new System.Drawing.Point(48, 179);
			this.buttonEnter.Name = "buttonEnter";
			this.buttonEnter.Size = new System.Drawing.Size(75, 23);
			this.buttonEnter.TabIndex = 4;
			this.buttonEnter.Text = "button1";
			this.buttonEnter.UseVisualStyleBackColor = true;
			// 
			// buttonRegisret
			// 
			this.buttonRegisret.Location = new System.Drawing.Point(254, 179);
			this.buttonRegisret.Name = "buttonRegisret";
			this.buttonRegisret.Size = new System.Drawing.Size(75, 23);
			this.buttonRegisret.TabIndex = 5;
			this.buttonRegisret.Text = "button2";
			this.buttonRegisret.UseVisualStyleBackColor = true;
			// 
			// FormAuth
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(418, 260);
			this.Controls.Add(this.buttonRegisret);
			this.Controls.Add(this.buttonEnter);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.textBoxPasword);
			this.Controls.Add(this.textBoxEmail);
			this.Controls.Add(this.label1);
			this.Name = "FormAuth";
			this.Text = "Авторизация";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox textBoxEmail;
		private System.Windows.Forms.TextBox textBoxPasword;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button buttonEnter;
		private System.Windows.Forms.Button buttonRegisret;
	}
}