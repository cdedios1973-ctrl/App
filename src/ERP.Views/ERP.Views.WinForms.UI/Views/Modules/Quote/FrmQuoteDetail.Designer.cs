namespace ERP.Views.WinForms.UI.Views.Modules.Quote
{
    partial class FrmQuoteDetail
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
            pnlDetail = new Panel();
            pnlActions = new Panel();
            btnCloseB = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            textBox7 = new TextBox();
            dataGridView1 = new DataGridView();
            pnlItem = new Panel();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            button4 = new Button();
            textBox3 = new TextBox();
            button3 = new Button();
            textBox2 = new TextBox();
            button2 = new Button();
            button1 = new Button();
            label6 = new Label();
            label5 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            label2 = new Label();
            lblSep001 = new Label();
            lblList = new Label();
            label1 = new Label();
            pnlFooter = new Panel();
            pnlTitle = new Panel();
            lblIcon = new Label();
            btnMinimize = new Button();
            btnClose = new Button();
            lblQuoteTtile = new Label();
            pnlMaster = new Panel();
            button5 = new Button();
            textBox1 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            pnlDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlItem.SuspendLayout();
            pnlTitle.SuspendLayout();
            pnlMaster.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDetail
            // 
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDetail.Controls.Add(pnlActions);
            pnlDetail.Controls.Add(textBox7);
            pnlDetail.Controls.Add(dataGridView1);
            pnlDetail.Controls.Add(pnlItem);
            pnlDetail.Controls.Add(label6);
            pnlDetail.Controls.Add(label5);
            pnlDetail.Controls.Add(flowLayoutPanel2);
            pnlDetail.Controls.Add(label2);
            pnlDetail.Controls.Add(lblSep001);
            pnlDetail.Controls.Add(lblList);
            pnlDetail.Controls.Add(label1);
            pnlDetail.Location = new Point(27, 143);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(835, 413);
            pnlDetail.TabIndex = 115;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnCloseB);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(441, 363);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(378, 38);
            pnlActions.TabIndex = 120;
            // 
            // btnCloseB
            // 
            btnCloseB.BackColor = Color.FromArgb(230, 230, 230);
            btnCloseB.FlatAppearance.BorderColor = Color.Gray;
            btnCloseB.FlatAppearance.BorderSize = 0;
            btnCloseB.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnCloseB.FlatStyle = FlatStyle.Flat;
            btnCloseB.Font = new Font("Segoe UI", 9.75F);
            btnCloseB.ForeColor = Color.Black;
            btnCloseB.Location = new Point(262, 4);
            btnCloseB.Name = "btnCloseB";
            btnCloseB.Size = new Size(110, 31);
            btnCloseB.TabIndex = 33;
            btnCloseB.Tag = "";
            btnCloseB.Text = " Cerrar";
            btnCloseB.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 120, 212);
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderColor = Color.Gray;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.75F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(9, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 31);
            btnSave.TabIndex = 6;
            btnSave.Tag = "";
            btnSave.Text = " &Guardar";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(230, 230, 230);
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderColor = Color.Gray;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(125, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.WhiteSmoke;
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Location = new Point(252, 372);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(127, 23);
            textBox7.TabIndex = 119;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Gainsboro;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 76);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(809, 190);
            dataGridView1.TabIndex = 117;
            // 
            // pnlItem
            // 
            pnlItem.Controls.Add(textBox6);
            pnlItem.Controls.Add(textBox5);
            pnlItem.Controls.Add(textBox4);
            pnlItem.Controls.Add(button4);
            pnlItem.Controls.Add(textBox3);
            pnlItem.Controls.Add(button3);
            pnlItem.Controls.Add(textBox2);
            pnlItem.Controls.Add(button2);
            pnlItem.Controls.Add(button1);
            pnlItem.Location = new Point(10, 36);
            pnlItem.Name = "pnlItem";
            pnlItem.Size = new Size(809, 34);
            pnlItem.TabIndex = 116;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.WhiteSmoke;
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Location = new Point(629, 6);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(106, 23);
            textBox6.TabIndex = 118;
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.WhiteSmoke;
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Location = new Point(578, 6);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(45, 23);
            textBox5.TabIndex = 117;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.WhiteSmoke;
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Location = new Point(473, 6);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(99, 23);
            textBox4.TabIndex = 116;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 120, 212);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.Green;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(741, 3);
            button4.Name = "button4";
            button4.Size = new Size(61, 28);
            button4.TabIndex = 115;
            button4.Text = "Añadir";
            button4.UseVisualStyleBackColor = false;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.WhiteSmoke;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(33, 6);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(322, 23);
            textBox3.TabIndex = 113;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 120, 212);
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(3, 3);
            button3.Name = "button3";
            button3.Size = new Size(24, 28);
            button3.TabIndex = 114;
            button3.Text = "🔍";
            button3.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.Location = new Point(397, 6);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(40, 23);
            textBox2.TabIndex = 113;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 120, 212);
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(443, 3);
            button2.Name = "button2";
            button2.Size = new Size(24, 28);
            button2.TabIndex = 1;
            button2.Text = "-";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 120, 212);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(367, 3);
            button1.Name = "button1";
            button1.Size = new Size(24, 28);
            button1.TabIndex = 0;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.BackColor = Color.Transparent;
            label6.FlatStyle = FlatStyle.Flat;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(64, 64, 64);
            label6.Location = new Point(192, 374);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 115;
            label6.Text = "Total:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.BackColor = Color.Transparent;
            label5.FlatStyle = FlatStyle.Flat;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(10, 269);
            label5.Name = "label5";
            label5.Size = new Size(78, 17);
            label5.TabIndex = 114;
            label5.Text = "Impuestos";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Location = new Point(10, 289);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(809, 55);
            flowLayoutPanel2.TabIndex = 113;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(15, 76, 129);
            label2.Location = new Point(1314, 576);
            label2.Name = "label2";
            label2.Size = new Size(153, 44);
            label2.TabIndex = 111;
            label2.Text = "Find me on LinkedIn";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(0, 31);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(834, 2);
            lblSep001.TabIndex = 108;
            // 
            // lblList
            // 
            lblList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblList.BackColor = Color.Transparent;
            lblList.FlatStyle = FlatStyle.Flat;
            lblList.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblList.ForeColor = Color.FromArgb(64, 64, 64);
            lblList.Location = new Point(10, 8);
            lblList.Name = "lblList";
            lblList.Size = new Size(78, 17);
            lblList.TabIndex = 109;
            lblList.Text = " Detalle";
            lblList.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 64, 0);
            label1.Location = new Point(10, 576);
            label1.Name = "label1";
            label1.Size = new Size(231, 44);
            label1.TabIndex = 0;
            label1.Text = "// TODO : Hire me";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.ScrollBar;
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 564);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(888, 4);
            pnlFooter.TabIndex = 114;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = SystemColors.ScrollBar;
            pnlTitle.Controls.Add(lblIcon);
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Controls.Add(lblQuoteTtile);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(888, 31);
            pnlTitle.TabIndex = 113;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.FromArgb(64, 64, 64);
            lblIcon.Location = new Point(27, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(34, 30);
            lblIcon.TabIndex = 108;
            lblIcon.Text = "";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F);
            btnMinimize.ForeColor = Color.FromArgb(64, 64, 64);
            btnMinimize.Location = new Point(828, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(30, 31);
            btnMinimize.TabIndex = 101;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.FromArgb(64, 64, 64);
            btnClose.Location = new Point(858, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(30, 31);
            btnClose.TabIndex = 102;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblQuoteTtile
            // 
            lblQuoteTtile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblQuoteTtile.AutoSize = true;
            lblQuoteTtile.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblQuoteTtile.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuoteTtile.Location = new Point(232, 7);
            lblQuoteTtile.Name = "lblQuoteTtile";
            lblQuoteTtile.Size = new Size(111, 17);
            lblQuoteTtile.TabIndex = 0;
            lblQuoteTtile.Text = "Presupuesto de :";
            lblQuoteTtile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMaster
            // 
            pnlMaster.Controls.Add(button5);
            pnlMaster.Controls.Add(textBox1);
            pnlMaster.Controls.Add(label3);
            pnlMaster.Controls.Add(label4);
            pnlMaster.Location = new Point(27, 37);
            pnlMaster.Name = "pnlMaster";
            pnlMaster.Size = new Size(835, 100);
            pnlMaster.TabIndex = 116;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 120, 212);
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.White;
            button5.Location = new Point(96, 2);
            button5.Name = "button5";
            button5.Size = new Size(24, 28);
            button5.TabIndex = 115;
            button5.Text = "🔍";
            button5.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.Location = new Point(126, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(686, 23);
            textBox1.TabIndex = 112;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.BackColor = Color.Silver;
            label3.Location = new Point(0, 30);
            label3.Name = "label3";
            label3.Size = new Size(834, 2);
            label3.TabIndex = 110;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.BackColor = Color.Transparent;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(10, 7);
            label4.Name = "label4";
            label4.Size = new Size(78, 17);
            label4.TabIndex = 111;
            label4.Text = " Cliente";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmQuoteDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 568);
            Controls.Add(pnlMaster);
            Controls.Add(pnlDetail);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            MinimizeBox = false;
            Name = "FrmQuoteDetail";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "FrmQuoteDetail";
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlItem.ResumeLayout(false);
            pnlItem.PerformLayout();
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            pnlMaster.ResumeLayout(false);
            pnlMaster.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDetail;
        private Label label2;
        private Label lblSep001;
        private Panel pnlList;
        private Controls.ItemCards.Billing.icardOrder icardOrder1;
        private Label lblList;
        private Label label1;
        private Panel pnlFooter;
        private Panel pnlTitle;
        private Label lblIcon;
        private Button btnMinimize;
        private Button btnClose;
        private Label lblQuoteTtile;
        private Panel pnlMaster;
        private Label label3;
        private Label label4;
        private Label label5;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label6;
        private TextBox textBox1;
        private Panel pnlItem;
        private Button button2;
        private Button button1;
        private TextBox textBox2;
        private Button button3;
        private TextBox textBox5;
        private TextBox textBox4;
        private Button button4;
        private TextBox textBox3;
        private TextBox textBox6;
        private DataGridView dataGridView1;
        private TextBox textBox7;
        private Button button5;
        private Panel pnlActions;
        private Button btnCloseB;
        private Button btnSave;
        private Button btnDelete;
    }
}