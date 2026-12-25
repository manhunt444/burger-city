namespace BurgerCity
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelStart = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.pictureBoxAd = new System.Windows.Forms.PictureBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnOpenCart = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.clbToppings = new System.Windows.Forms.CheckedListBox();
            this.lblCalories = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lstMenu = new System.Windows.Forms.ListBox();
            this.panelCheckout = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.rtbCart = new System.Windows.Forms.RichTextBox();
            this.btnContinue = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.switchTakeout = new System.Windows.Forms.CheckBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.textAddress = new System.Windows.Forms.TextBox();
            this.panelReceipt = new System.Windows.Forms.Panel();
            this.progressCollect = new System.Windows.Forms.ProgressBar();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.timerCollect = new System.Windows.Forms.Timer(this.components);
            this.panelStart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAd)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelCheckout.SuspendLayout();
            this.panelReceipt.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelStart
            // 
            this.panelStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(176)))), ((int)(((byte)(225)))));
            this.panelStart.Controls.Add(this.label1);
            this.panelStart.Controls.Add(this.labelWelcome);
            this.panelStart.Controls.Add(this.btnOrder);
            this.panelStart.Controls.Add(this.pictureBoxAd);
            this.panelStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStart.Location = new System.Drawing.Point(0, 0);
            this.panelStart.Name = "panelStart";
            this.panelStart.Size = new System.Drawing.Size(400, 700);
            this.panelStart.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(27, 486);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 22);
            this.label1.TabIndex = 4;
            this.label1.Text = "ФУТУРИСТИЧЕСКИЙ ПЕРЕКУС";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelWelcome
            // 
            this.labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWelcome.ForeColor = System.Drawing.Color.White;
            this.labelWelcome.Location = new System.Drawing.Point(27, 28);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(333, 22);
            this.labelWelcome.TabIndex = 3;
            this.labelWelcome.Text = "WELCOME TO BURGERCITY";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxAd
            // 
            this.pictureBoxAd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxAd.BackgroundImage")));
            this.pictureBoxAd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBoxAd.Location = new System.Drawing.Point(27, 19);
            this.pictureBoxAd.Name = "pictureBoxAd";
            this.pictureBoxAd.Size = new System.Drawing.Size(333, 504);
            this.pictureBoxAd.TabIndex = 2;
            this.pictureBoxAd.TabStop = false;
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnOrder.FlatAppearance.BorderSize = 2;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOrder.ForeColor = System.Drawing.Color.White;
            this.btnOrder.Location = new System.Drawing.Point(27, 529);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(333, 66);
            this.btnOrder.TabIndex = 0;
            this.btnOrder.Text = "СДЕЛАТЬ ЗАКАЗ";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(176)))), ((int)(((byte)(225)))));
            this.panelMenu.Controls.Add(this.btnOpenCart);
            this.panelMenu.Controls.Add(this.btnAddToCart);
            this.panelMenu.Controls.Add(this.clbToppings);
            this.panelMenu.Controls.Add(this.lblCalories);
            this.panelMenu.Controls.Add(this.lblDescription);
            this.panelMenu.Controls.Add(this.lstMenu);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(400, 700);
            this.panelMenu.TabIndex = 1;
            this.panelMenu.VisibleChanged += new System.EventHandler(this.panelMenu_VisibleChanged);
            // 
            // btnOpenCart
            // 
            this.btnOpenCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnOpenCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnOpenCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenCart.ForeColor = System.Drawing.Color.White;
            this.btnOpenCart.Location = new System.Drawing.Point(142, 249);
            this.btnOpenCart.Name = "btnOpenCart";
            this.btnOpenCart.Size = new System.Drawing.Size(258, 51);
            this.btnOpenCart.TabIndex = 5;
            this.btnOpenCart.Text = "Открыть Корзину";
            this.btnOpenCart.UseVisualStyleBackColor = false;
            this.btnOpenCart.Click += new System.EventHandler(this.btnOpenCart_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnAddToCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(6, 249);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(130, 51);
            this.btnAddToCart.TabIndex = 4;
            this.btnAddToCart.Text = "Добавить в корзину";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // clbToppings
            // 
            this.clbToppings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.clbToppings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbToppings.ForeColor = System.Drawing.Color.White;
            this.clbToppings.FormattingEnabled = true;
            this.clbToppings.Items.AddRange(new object[] {
            "Сыр",
            "Соус",
            "Бекон",
            "Огурцы",
            "Халапеньо"});
            this.clbToppings.Location = new System.Drawing.Point(160, 3);
            this.clbToppings.Name = "clbToppings";
            this.clbToppings.Size = new System.Drawing.Size(237, 136);
            this.clbToppings.TabIndex = 3;
            // 
            // lblCalories
            // 
            this.lblCalories.AutoSize = true;
            this.lblCalories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lblCalories.ForeColor = System.Drawing.Color.White;
            this.lblCalories.Location = new System.Drawing.Point(3, 191);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(10, 16);
            this.lblCalories.TabIndex = 2;
            this.lblCalories.Text = " ";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lblDescription.ForeColor = System.Drawing.Color.White;
            this.lblDescription.Location = new System.Drawing.Point(3, 166);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(10, 16);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = " ";
            // 
            // lstMenu
            // 
            this.lstMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lstMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMenu.ForeColor = System.Drawing.Color.White;
            this.lstMenu.FormattingEnabled = true;
            this.lstMenu.ItemHeight = 16;
            this.lstMenu.Location = new System.Drawing.Point(3, 3);
            this.lstMenu.Name = "lstMenu";
            this.lstMenu.Size = new System.Drawing.Size(153, 160);
            this.lstMenu.TabIndex = 0;
            this.lstMenu.SelectedIndexChanged += new System.EventHandler(this.lstMenu_SelectedIndexChanged);
            // 
            // panelCheckout
            // 
            this.panelCheckout.Controls.Add(this.lblTotal);
            this.panelCheckout.Controls.Add(this.rtbCart);
            this.panelCheckout.Controls.Add(this.btnContinue);
            this.panelCheckout.Controls.Add(this.btnPay);
            this.panelCheckout.Controls.Add(this.switchTakeout);
            this.panelCheckout.Controls.Add(this.lblAddress);
            this.panelCheckout.Controls.Add(this.textAddress);
            this.panelCheckout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCheckout.Location = new System.Drawing.Point(0, 0);
            this.panelCheckout.Name = "panelCheckout";
            this.panelCheckout.Size = new System.Drawing.Size(400, 700);
            this.panelCheckout.TabIndex = 6;
            this.panelCheckout.VisibleChanged += new System.EventHandler(this.panelCheckout_VisibleChanged);
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(3, 334);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(394, 27);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Итого";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rtbCart
            // 
            this.rtbCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.rtbCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCart.Location = new System.Drawing.Point(3, 60);
            this.rtbCart.Name = "rtbCart";
            this.rtbCart.Size = new System.Drawing.Size(394, 271);
            this.rtbCart.TabIndex = 5;
            this.rtbCart.Text = "";
            // 
            // btnContinue
            // 
            this.btnContinue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnContinue.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinue.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnContinue.ForeColor = System.Drawing.Color.White;
            this.btnContinue.Location = new System.Drawing.Point(0, 364);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(80, 48);
            this.btnContinue.TabIndex = 4;
            this.btnContinue.Text = "НАЗАД";
            this.btnContinue.UseVisualStyleBackColor = false;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnPay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(88, 364);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(312, 47);
            this.btnPay.TabIndex = 3;
            this.btnPay.Text = "ОПЛАТИТЬ";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // switchTakeout
            // 
            this.switchTakeout.AutoSize = true;
            this.switchTakeout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.switchTakeout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.switchTakeout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.switchTakeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.switchTakeout.ForeColor = System.Drawing.Color.White;
            this.switchTakeout.Location = new System.Drawing.Point(317, 9);
            this.switchTakeout.Name = "switchTakeout";
            this.switchTakeout.Size = new System.Drawing.Size(83, 20);
            this.switchTakeout.TabIndex = 2;
            this.switchTakeout.Text = "С собой";
            this.switchTakeout.UseVisualStyleBackColor = false;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAddress.ForeColor = System.Drawing.Color.White;
            this.lblAddress.Location = new System.Drawing.Point(3, 10);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(191, 16);
            this.lblAddress.TabIndex = 1;
            this.lblAddress.Text = "Введите адрес доставки";
            // 
            // textAddress
            // 
            this.textAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.textAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textAddress.ForeColor = System.Drawing.Color.White;
            this.textAddress.Location = new System.Drawing.Point(3, 32);
            this.textAddress.Name = "textAddress";
            this.textAddress.Size = new System.Drawing.Size(394, 15);
            this.textAddress.TabIndex = 0;
            // 
            // panelReceipt
            // 
            this.panelReceipt.Controls.Add(this.progressCollect);
            this.panelReceipt.Controls.Add(this.btnClose);
            this.panelReceipt.Controls.Add(this.lblOrderNumber);
            this.panelReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReceipt.Location = new System.Drawing.Point(0, 0);
            this.panelReceipt.Name = "panelReceipt";
            this.panelReceipt.Size = new System.Drawing.Size(400, 700);
            this.panelReceipt.TabIndex = 7;
            // 
            // progressCollect
            // 
            this.progressCollect.Location = new System.Drawing.Point(3, 490);
            this.progressCollect.MarqueeAnimationSpeed = 10;
            this.progressCollect.Name = "progressCollect";
            this.progressCollect.Size = new System.Drawing.Size(394, 23);
            this.progressCollect.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(157)))));
            this.btnClose.FlatAppearance.BorderSize = 2;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(0, 601);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(400, 65);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Закрыть меню";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(147)))), ((int)(((byte)(193)))));
            this.lblOrderNumber.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblOrderNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOrderNumber.ForeColor = System.Drawing.Color.White;
            this.lblOrderNumber.Location = new System.Drawing.Point(0, 115);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(400, 371);
            this.lblOrderNumber.TabIndex = 0;
            this.lblOrderNumber.Text = "ifyouseethisthenimessedup";
            this.lblOrderNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerCollect
            // 
            this.timerCollect.Interval = 500;
            this.timerCollect.Tick += new System.EventHandler(this.timerCollect_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(176)))), ((int)(((byte)(225)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(400, 700);
            this.ControlBox = false;
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelStart);
            this.Controls.Add(this.panelReceipt);
            this.Controls.Add(this.panelCheckout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Welcome to BurgerCity!";
            this.panelStart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAd)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelCheckout.ResumeLayout(false);
            this.panelCheckout.PerformLayout();
            this.panelReceipt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelStart;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.PictureBox pictureBoxAd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.ListBox lstMenu;
        private System.Windows.Forms.Button btnOpenCart;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.CheckedListBox clbToppings;
        private System.Windows.Forms.Label lblCalories;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel panelCheckout;
        private System.Windows.Forms.TextBox textAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Button btnContinue;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.CheckBox switchTakeout;
        private System.Windows.Forms.RichTextBox rtbCart;
        private System.Windows.Forms.Panel panelReceipt;
        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.ProgressBar progressCollect;
        private System.Windows.Forms.Timer timerCollect;
    }
}

