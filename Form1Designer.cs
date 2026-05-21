namespace LR26_WORKING
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;

        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;

        private System.Windows.Forms.ComboBox comboBox1;

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReplace;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();

            this.lblSurname = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCompany = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();

            this.comboBox1 = new System.Windows.Forms.ComboBox();

            this.button1 = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReplace = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.txtSurname.Location =
                new System.Drawing.Point(150, 30);

            this.txtSurname.Size =
                new System.Drawing.Size(250, 22);

            this.txtName.Location =
                new System.Drawing.Point(150, 70);

            this.txtName.Size =
                new System.Drawing.Size(250, 22);

            this.txtCompany.Location =
                new System.Drawing.Point(150, 110);

            this.txtCompany.Size =
                new System.Drawing.Size(250, 22);

            this.txtPhone.Location =
                new System.Drawing.Point(150, 150);

            this.txtPhone.Size =
                new System.Drawing.Size(250, 22);

         
            this.txtEmail.Location =
                new System.Drawing.Point(150, 190);

            this.txtEmail.Size =
                new System.Drawing.Size(250, 22);

           

            this.lblSurname.Text = "Прізвище";
            this.lblSurname.Location =
                new System.Drawing.Point(30, 30);

            this.lblSurname.AutoSize = true;

            this.lblName.Text = "Ім'я";
            this.lblName.Location =
                new System.Drawing.Point(30, 70);

            this.lblName.AutoSize = true;

            this.lblCompany.Text = "Компанія";
            this.lblCompany.Location =
                new System.Drawing.Point(30, 110);

            this.lblCompany.AutoSize = true;

            this.lblPhone.Text = "Телефон";
            this.lblPhone.Location =
                new System.Drawing.Point(30, 150);

            this.lblPhone.AutoSize = true;

            this.lblEmail.Text = "Email";
            this.lblEmail.Location =
                new System.Drawing.Point(30, 190);

            this.lblEmail.AutoSize = true;

          
            this.comboBox1.Location =
                new System.Drawing.Point(150, 230);

            this.comboBox1.Size =
                new System.Drawing.Size(250, 24);

         
            this.button1.Location =
                new System.Drawing.Point(30, 290);

            this.button1.Size =
                new System.Drawing.Size(120, 35);

            this.button1.Text = "Створити";

            this.button1.Click +=
                new System.EventHandler(
                    this.button1_Click
                );

         
            this.btnPreview.Location =
                new System.Drawing.Point(170, 290);

            this.btnPreview.Size =
                new System.Drawing.Size(120, 35);

            this.btnPreview.Text =
                "Перегляд";

            this.btnPreview.Click +=
                new System.EventHandler(
                    this.btnPreview_Click
                );

           
            this.btnSave.Location =
                new System.Drawing.Point(310, 290);

            this.btnSave.Size =
                new System.Drawing.Size(120, 35);

            this.btnSave.Text =
                "Зберегти";

            this.btnSave.Click +=
                new System.EventHandler(
                    this.btnSave_Click
                );

          
            this.btnReplace.Location =
                new System.Drawing.Point(450, 290);

            this.btnReplace.Size =
                new System.Drawing.Size(140, 35);

            this.btnReplace.Text =
                "Пошук/заміна";

            this.btnReplace.Click +=
                new System.EventHandler(
                    this.btnReplace_Click
                );

           
            this.ClientSize =
                new System.Drawing.Size(650, 380);

            this.Controls.Add(this.txtSurname);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtCompany);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtEmail);

            this.Controls.Add(this.lblSurname);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCompany);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblEmail);

            this.Controls.Add(this.comboBox1);

            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnReplace);

            this.Text = "LR26";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
