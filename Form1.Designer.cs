namespace DeliveryDispatchSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSender = new System.Windows.Forms.Panel();
            this.lblSender = new System.Windows.Forms.Label();
            this.txtSender = new System.Windows.Forms.TextBox();
            this.pnlReceiver = new System.Windows.Forms.Panel();
            this.lblReceiver = new System.Windows.Forms.Label();
            this.txtReceiver = new System.Windows.Forms.TextBox();
            this.pnlAddress = new System.Windows.Forms.Panel();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pnlDeliveryType = new System.Windows.Forms.Panel();
            this.lblDeliveryType = new System.Windows.Forms.Label();
            this.cboDeliveryType = new System.Windows.Forms.ComboBox();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.pnlSendDate = new System.Windows.Forms.Panel();
            this.lblSendDate = new System.Windows.Forms.Label();
            this.dtpSendDate = new System.Windows.Forms.DateTimePicker();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.pnlListArea = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.IvDelivery = new System.Windows.Forms.ListView();
            this.colSender = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colReceiver = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDeliveryType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSendDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlSender.SuspendLayout();
            this.pnlReceiver.SuspendLayout();
            this.pnlAddress.SuspendLayout();
            this.pnlDeliveryType.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlSendDate.SuspendLayout();
            this.pnlListArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(652, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "택배 발송 관리";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSender
            // 
            this.pnlSender.BackColor = System.Drawing.Color.White;
            this.pnlSender.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSender.Controls.Add(this.txtSender);
            this.pnlSender.Controls.Add(this.lblSender);
            this.pnlSender.Location = new System.Drawing.Point(24, 54);
            this.pnlSender.Name = "pnlSender";
            this.pnlSender.Size = new System.Drawing.Size(316, 68);
            this.pnlSender.TabIndex = 1;
            // 
            // lblSender
            // 
            this.lblSender.AutoSize = true;
            this.lblSender.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblSender.ForeColor = System.Drawing.Color.DimGray;
            this.lblSender.Location = new System.Drawing.Point(14, 9);
            this.lblSender.Name = "lblSender";
            this.lblSender.Size = new System.Drawing.Size(83, 17);
            this.lblSender.TabIndex = 0;
            this.lblSender.Text = "보내는 사람";
            // 
            // txtSender
            // 
            this.txtSender.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSender.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.txtSender.Location = new System.Drawing.Point(16, 33);
            this.txtSender.Name = "txtSender";
            this.txtSender.Size = new System.Drawing.Size(284, 22);
            this.txtSender.TabIndex = 1;
            // 
            // pnlReceiver
            // 
            this.pnlReceiver.BackColor = System.Drawing.Color.White;
            this.pnlReceiver.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReceiver.Controls.Add(this.txtReceiver);
            this.pnlReceiver.Controls.Add(this.lblReceiver);
            this.pnlReceiver.Location = new System.Drawing.Point(360, 54);
            this.pnlReceiver.Name = "pnlReceiver";
            this.pnlReceiver.Size = new System.Drawing.Size(316, 68);
            this.pnlReceiver.TabIndex = 2;
            // 
            // lblReceiver
            // 
            this.lblReceiver.AutoSize = true;
            this.lblReceiver.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblReceiver.ForeColor = System.Drawing.Color.DimGray;
            this.lblReceiver.Location = new System.Drawing.Point(14, 9);
            this.lblReceiver.Name = "lblReceiver";
            this.lblReceiver.Size = new System.Drawing.Size(68, 17);
            this.lblReceiver.TabIndex = 0;
            this.lblReceiver.Text = "받는 사람";
            // 
            // txtReceiver
            // 
            this.txtReceiver.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceiver.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.txtReceiver.Location = new System.Drawing.Point(16, 33);
            this.txtReceiver.Name = "txtReceiver";
            this.txtReceiver.Size = new System.Drawing.Size(284, 22);
            this.txtReceiver.TabIndex = 1;
            // 
            // pnlAddress
            // 
            this.pnlAddress.BackColor = System.Drawing.Color.White;
            this.pnlAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddress.Controls.Add(this.txtAddress);
            this.pnlAddress.Controls.Add(this.lblAddress);
            this.pnlAddress.Location = new System.Drawing.Point(24, 130);
            this.pnlAddress.Name = "pnlAddress";
            this.pnlAddress.Size = new System.Drawing.Size(652, 68);
            this.pnlAddress.TabIndex = 3;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblAddress.ForeColor = System.Drawing.Color.DimGray;
            this.lblAddress.Location = new System.Drawing.Point(14, 9);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(68, 17);
            this.lblAddress.TabIndex = 0;
            this.lblAddress.Text = "배송 주소";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.txtAddress.Location = new System.Drawing.Point(16, 33);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(620, 22);
            this.txtAddress.TabIndex = 1;
            // 
            // pnlDeliveryType
            // 
            this.pnlDeliveryType.BackColor = System.Drawing.Color.White;
            this.pnlDeliveryType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeliveryType.Controls.Add(this.cboDeliveryType);
            this.pnlDeliveryType.Controls.Add(this.lblDeliveryType);
            this.pnlDeliveryType.Location = new System.Drawing.Point(24, 206);
            this.pnlDeliveryType.Name = "pnlDeliveryType";
            this.pnlDeliveryType.Size = new System.Drawing.Size(316, 68);
            this.pnlDeliveryType.TabIndex = 4;
            // 
            // lblDeliveryType
            // 
            this.lblDeliveryType.AutoSize = true;
            this.lblDeliveryType.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblDeliveryType.ForeColor = System.Drawing.Color.DimGray;
            this.lblDeliveryType.Location = new System.Drawing.Point(14, 9);
            this.lblDeliveryType.Name = "lblDeliveryType";
            this.lblDeliveryType.Size = new System.Drawing.Size(68, 17);
            this.lblDeliveryType.TabIndex = 0;
            this.lblDeliveryType.Text = "배송 종류";
            // 
            // cboDeliveryType
            // 
            this.cboDeliveryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeliveryType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboDeliveryType.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.cboDeliveryType.FormattingEnabled = true;
            this.cboDeliveryType.Items.AddRange(new object[] {
            "일반택배",
            "빠른택배",
            "기타"});
            this.cboDeliveryType.Location = new System.Drawing.Point(16, 32);
            this.cboDeliveryType.Name = "cboDeliveryType";
            this.cboDeliveryType.Size = new System.Drawing.Size(284, 25);
            this.cboDeliveryType.TabIndex = 1;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.White;
            this.pnlStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatus.Controls.Add(this.cboStatus);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(360, 206);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(316, 68);
            this.pnlStatus.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(14, 9);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(68, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "배송 상태";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "접수",
            "배송중",
            "배송완료"});
            this.cboStatus.Location = new System.Drawing.Point(16, 32);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(284, 25);
            this.cboStatus.TabIndex = 1;
            // 
            // pnlSendDate
            // 
            this.pnlSendDate.BackColor = System.Drawing.Color.White;
            this.pnlSendDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSendDate.Controls.Add(this.dtpSendDate);
            this.pnlSendDate.Controls.Add(this.lblSendDate);
            this.pnlSendDate.Location = new System.Drawing.Point(24, 282);
            this.pnlSendDate.Name = "pnlSendDate";
            this.pnlSendDate.Size = new System.Drawing.Size(652, 68);
            this.pnlSendDate.TabIndex = 6;
            // 
            // lblSendDate
            // 
            this.lblSendDate.AutoSize = true;
            this.lblSendDate.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblSendDate.ForeColor = System.Drawing.Color.DimGray;
            this.lblSendDate.Location = new System.Drawing.Point(14, 9);
            this.lblSendDate.Name = "lblSendDate";
            this.lblSendDate.Size = new System.Drawing.Size(68, 17);
            this.lblSendDate.TabIndex = 0;
            this.lblSendDate.Text = "발송 날짜";
            // 
            // dtpSendDate
            // 
            this.dtpSendDate.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.dtpSendDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSendDate.Location = new System.Drawing.Point(16, 32);
            this.dtpSendDate.Name = "dtpSendDate";
            this.dtpSendDate.Size = new System.Drawing.Size(240, 25);
            this.dtpSendDate.TabIndex = 1;
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnInsert.Location = new System.Drawing.Point(180, 362);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(72, 36);
            this.btnInsert.TabIndex = 7;
            this.btnInsert.Text = "등록";
            this.btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnUpdate.Location = new System.Drawing.Point(260, 362);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(72, 36);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "수정";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.btnDelete.Location = new System.Drawing.Point(340, 362);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(72, 36);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLoad.Location = new System.Drawing.Point(420, 362);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(96, 36);
            this.btnLoad.TabIndex = 10;
            this.btnLoad.Text = "전체조회";
            this.btnLoad.UseVisualStyleBackColor = false;
            // 
            // pnlListArea
            // 
            this.pnlListArea.BackColor = System.Drawing.Color.White;
            this.pnlListArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListArea.Controls.Add(this.IvDelivery);
            this.pnlListArea.Controls.Add(this.lblListTitle);
            this.pnlListArea.Location = new System.Drawing.Point(24, 410);
            this.pnlListArea.Name = "pnlListArea";
            this.pnlListArea.Size = new System.Drawing.Size(652, 220);
            this.pnlListArea.TabIndex = 11;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("맑은 고딕", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListTitle.Location = new System.Drawing.Point(16, 12);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(156, 19);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "택배 목록 (ListView)";
            // 
            // IvDelivery
            // 
            this.IvDelivery.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IvDelivery.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSender,
            this.colReceiver,
            this.colAddress,
            this.colDeliveryType,
            this.colStatus,
            this.colSendDate});
            this.IvDelivery.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.IvDelivery.FullRowSelect = true;
            this.IvDelivery.GridLines = true;
            this.IvDelivery.Location = new System.Drawing.Point(16, 40);
            this.IvDelivery.MultiSelect = false;
            this.IvDelivery.Name = "IvDelivery";
            this.IvDelivery.Size = new System.Drawing.Size(618, 166);
            this.IvDelivery.TabIndex = 1;
            this.IvDelivery.UseCompatibleStateImageBehavior = false;
            this.IvDelivery.View = System.Windows.Forms.View.Details;
            // 
            // colSender
            // 
            this.colSender.Text = "보내는 사람";
            this.colSender.Width = 100;
            // 
            // colReceiver
            // 
            this.colReceiver.Text = "받는 사람";
            this.colReceiver.Width = 100;
            // 
            // colAddress
            // 
            this.colAddress.Text = "배송 주소";
            this.colAddress.Width = 155;
            // 
            // colDeliveryType
            // 
            this.colDeliveryType.Text = "배송 종류";
            this.colDeliveryType.Width = 90;
            // 
            // colStatus
            // 
            this.colStatus.Text = "상태";
            this.colStatus.Width = 80;
            // 
            // colSendDate
            // 
            this.colSendDate.Text = "발송 날짜";
            this.colSendDate.Width = 90;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(700, 646);
            this.Controls.Add(this.pnlListArea);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.pnlSendDate);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlDeliveryType);
            this.Controls.Add(this.pnlAddress);
            this.Controls.Add(this.pnlReceiver);
            this.Controls.Add(this.pnlSender);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "택배 발송 관리";
            this.pnlSender.ResumeLayout(false);
            this.pnlSender.PerformLayout();
            this.pnlReceiver.ResumeLayout(false);
            this.pnlReceiver.PerformLayout();
            this.pnlAddress.ResumeLayout(false);
            this.pnlAddress.PerformLayout();
            this.pnlDeliveryType.ResumeLayout(false);
            this.pnlDeliveryType.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlSendDate.ResumeLayout(false);
            this.pnlSendDate.PerformLayout();
            this.pnlListArea.ResumeLayout(false);
            this.pnlListArea.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSender;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.TextBox txtSender;
        private System.Windows.Forms.Panel pnlReceiver;
        private System.Windows.Forms.Label lblReceiver;
        private System.Windows.Forms.TextBox txtReceiver;
        private System.Windows.Forms.Panel pnlAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel pnlDeliveryType;
        private System.Windows.Forms.Label lblDeliveryType;
        private System.Windows.Forms.ComboBox cboDeliveryType;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Panel pnlSendDate;
        private System.Windows.Forms.Label lblSendDate;
        private System.Windows.Forms.DateTimePicker dtpSendDate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Panel pnlListArea;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.ListView IvDelivery;
        private System.Windows.Forms.ColumnHeader colSender;
        private System.Windows.Forms.ColumnHeader colReceiver;
        private System.Windows.Forms.ColumnHeader colAddress;
        private System.Windows.Forms.ColumnHeader colDeliveryType;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colSendDate;
    }
}