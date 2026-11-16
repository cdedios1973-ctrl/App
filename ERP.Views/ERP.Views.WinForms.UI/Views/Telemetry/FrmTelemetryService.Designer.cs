namespace ERP.Views.WinForms.UI.Views.Telemetry
{
    partial class FrmTelemetryService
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
            pnlTitle = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            txtTelemetry = new TextBox();
            pnlMainContainer = new Panel();
            pnlTextBoxContainer = new Panel();
            pnlScroll = new Panel();
            btnScrollDown = new Button();
            btnScrollUp = new Button();
            pnlTitle.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            pnlTextBoxContainer.SuspendLayout();
            pnlScroll.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(45, 45, 45);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.ForeColor = Color.Silver;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Margin = new Padding(4, 3, 4, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(745, 26);
            pnlTitle.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Aptos Mono", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(5, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(171, 19);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "MONITOR DE SISTEMA";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 9F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnClose.Location = new Point(719, 3);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 23);
            btnClose.TabIndex = 4;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // txtTelemetry
            // 
            txtTelemetry.BackColor = Color.FromArgb(0, 0, 170);
            txtTelemetry.BorderStyle = BorderStyle.None;
            txtTelemetry.Dock = DockStyle.Fill;
            txtTelemetry.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelemetry.ForeColor = Color.FromArgb(170, 170, 170);
            txtTelemetry.Location = new Point(8, 8);
            txtTelemetry.Multiline = true;
            txtTelemetry.Name = "txtTelemetry";
            txtTelemetry.ReadOnly = true;
            txtTelemetry.Size = new Size(698, 131);
            txtTelemetry.TabIndex = 4;
            txtTelemetry.TabStop = false;
            txtTelemetry.WordWrap = false;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.BackColor = Color.Black;
            pnlMainContainer.BorderStyle = BorderStyle.FixedSingle;
            pnlMainContainer.Controls.Add(pnlTextBoxContainer);
            pnlMainContainer.Controls.Add(pnlTitle);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 0);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Size = new Size(747, 175);
            pnlMainContainer.TabIndex = 5;
            // 
            // pnlTextBoxContainer
            // 
            pnlTextBoxContainer.BackColor = Color.FromArgb(0, 0, 170);
            pnlTextBoxContainer.Controls.Add(txtTelemetry);
            pnlTextBoxContainer.Controls.Add(pnlScroll);
            pnlTextBoxContainer.Dock = DockStyle.Fill;
            pnlTextBoxContainer.Location = new Point(0, 26);
            pnlTextBoxContainer.Name = "pnlTextBoxContainer";
            pnlTextBoxContainer.Padding = new Padding(8);
            pnlTextBoxContainer.Size = new Size(745, 147);
            pnlTextBoxContainer.TabIndex = 6;
            // 
            // pnlScroll
            // 
            pnlScroll.Controls.Add(btnScrollDown);
            pnlScroll.Controls.Add(btnScrollUp);
            pnlScroll.Dock = DockStyle.Right;
            pnlScroll.Location = new Point(706, 8);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Padding = new Padding(2);
            pnlScroll.Size = new Size(31, 131);
            pnlScroll.TabIndex = 5;
            // 
            // btnScrollDown
            // 
            btnScrollDown.BackColor = Color.FromArgb(30, 30, 45);
            btnScrollDown.Dock = DockStyle.Bottom;
            btnScrollDown.FlatAppearance.BorderSize = 0;
            btnScrollDown.FlatStyle = FlatStyle.Flat;
            btnScrollDown.ForeColor = Color.White;
            btnScrollDown.Location = new Point(2, 106);
            btnScrollDown.Margin = new Padding(2);
            btnScrollDown.Name = "btnScrollDown";
            btnScrollDown.Size = new Size(27, 23);
            btnScrollDown.TabIndex = 1;
            btnScrollDown.Text = "▼";
            btnScrollDown.UseVisualStyleBackColor = false;
            // 
            // btnScrollUp
            // 
            btnScrollUp.BackColor = Color.FromArgb(30, 30, 45);
            btnScrollUp.Dock = DockStyle.Top;
            btnScrollUp.FlatAppearance.BorderSize = 0;
            btnScrollUp.FlatStyle = FlatStyle.Flat;
            btnScrollUp.ForeColor = Color.White;
            btnScrollUp.Location = new Point(2, 2);
            btnScrollUp.Name = "btnScrollUp";
            btnScrollUp.Size = new Size(27, 23);
            btnScrollUp.TabIndex = 0;
            btnScrollUp.Text = "▲";
            btnScrollUp.UseVisualStyleBackColor = false;
            // 
            // FrmTelemetryService
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(747, 175);
            ControlBox = false;
            Controls.Add(pnlMainContainer);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmTelemetryService";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmTelemetryService";
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlTextBoxContainer.ResumeLayout(false);
            pnlTextBoxContainer.PerformLayout();
            pnlScroll.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitle;
        private Button btnClose;
        private TextBox txtTelemetry;
        private Panel pnlMainContainer;
        private Label lblTitle;
        private Panel pnlTextBoxContainer;
        private Panel pnlScroll;
        private Button btnScrollDown;
        private Button btnScrollUp;
    }
}